import * as THREE from "three";

const mainHost = document.querySelector("#mainView");
const mirrorHost = document.querySelector("#mirrorView");
const frontMirrorHost = document.querySelector("#frontMirrorView");
const scene = new THREE.Scene();
scene.background = new THREE.Color(0x9db5c2);
scene.fog = new THREE.Fog(0x9db5c2, 18, 65);

const mainCamera = new THREE.PerspectiveCamera(48, 1, 0.1, 100);
mainCamera.position.set(5.6, 3.5, 6.5);
mainCamera.lookAt(0, 1.05, -0.2);

const mirrorCamera = new THREE.PerspectiveCamera(62, 1, 0.05, 24);
const frontMirrorCamera = new THREE.PerspectiveCamera(68, 1, 0.05, 24);
const mainRenderer = new THREE.WebGLRenderer({antialias:true, powerPreference:"low-power"});
const mirrorRenderer = new THREE.WebGLRenderer({antialias:true, powerPreference:"low-power"});
const frontMirrorRenderer = new THREE.WebGLRenderer({antialias:true, powerPreference:"low-power"});
for (const renderer of [mainRenderer, mirrorRenderer, frontMirrorRenderer]) {
  renderer.setPixelRatio(Math.min(window.devicePixelRatio || 1, 1.5));
  renderer.outputColorSpace = THREE.SRGBColorSpace;
}
mainHost.appendChild(mainRenderer.domElement);
mirrorHost.prepend(mirrorRenderer.domElement);
frontMirrorHost.prepend(frontMirrorRenderer.domElement);

scene.add(new THREE.HemisphereLight(0xe5f4ff, 0x5a6268, 2.1));
const sun = new THREE.DirectionalLight(0xffffff, 2.2);
sun.position.set(-4, 9, 5);
scene.add(sun);

const mat = (color, roughness=0.8) => new THREE.MeshStandardMaterial({color, roughness});
const asphalt = new THREE.Mesh(new THREE.PlaneGeometry(70,70), mat(0x454b50));
asphalt.rotation.x = -Math.PI/2;
asphalt.position.y = -0.04;
scene.add(asphalt);

const lineMat = mat(0xd7d3b9);
for(let z=-25;z<25;z+=5){
  const dash = new THREE.Mesh(new THREE.BoxGeometry(.12,.015,2.2),lineMat);
  dash.position.set(-2.3,.005,z);
  scene.add(dash);
}
const curbMat=mat(0xb9b6aa);
const curb = new THREE.Mesh(new THREE.BoxGeometry(.22,.22,48),curbMat);
curb.position.set(2.2,.08,-1);
scene.add(curb);
const verge = new THREE.Mesh(new THREE.BoxGeometry(5,.08,48),mat(0x68775e));
verge.position.set(4.8,-.08,-1);
scene.add(verge);

// Simplified truck geometry for camera-angle testing, not the actual Volcano model.
const truck = new THREE.Group();
scene.add(truck);
const chassis = new THREE.Mesh(new THREE.BoxGeometry(2.05,.48,4.6),mat(0x252b30));
chassis.position.set(0,.78,.15);truck.add(chassis);
const cab = new THREE.Mesh(new THREE.BoxGeometry(2.05,2.05,1.95),mat(0xd9dedf));
cab.position.set(0,1.95,-1.18);truck.add(cab);
const roof = new THREE.Mesh(new THREE.BoxGeometry(2.1,.16,2.0),mat(0xe8ebeb));
roof.position.set(0,3.04,-1.18);truck.add(roof);
const windshield = new THREE.Mesh(new THREE.BoxGeometry(1.72,.95,.035),new THREE.MeshStandardMaterial({color:0x253d4b,metalness:.2,roughness:.22}));
windshield.position.set(0,2.38,-2.17);truck.add(windshield);
const bumper = new THREE.Mesh(new THREE.BoxGeometry(2.12,.25,.22),mat(0x555d62));
bumper.position.set(0,.82,-2.22);truck.add(bumper);
const wheelMat=mat(0x151719,.95), hubMat=mat(0x9aa2a7,.4);
const wheels=[];
for(const x of [-1.08,1.08]){
  for(const z of [-1.55,1.55]){
    const wheel=new THREE.Mesh(new THREE.CylinderGeometry(.48,.48,.28,24),wheelMat);
    wheel.rotation.z=Math.PI/2;
    wheel.position.set(x,.52,z);
    truck.add(wheel);wheels.push(wheel);
    const hub=new THREE.Mesh(new THREE.CylinderGeometry(.2,.2,.295,20),hubMat);
    hub.rotation.z=Math.PI/2;hub.position.set(x*1.01,.52,z);truck.add(hub);
  }
}
const marker = new THREE.Mesh(new THREE.BoxGeometry(.48,.025,1.05),new THREE.MeshBasicMaterial({color:0xe7b94d}));
marker.position.set(1.34,.012,-2.45);scene.add(marker);

// Right-side down-facing camera: aimed at the front-right wheel and road edge.
const pitchInput=document.querySelector("#pitch");
const yawInput=document.querySelector("#yaw");
const pitchValue=document.querySelector("#pitchValue");
const yawValue=document.querySelector("#yawValue");
const rightPositionInputs=["rightX","rightY","rightZ"].map(id=>document.querySelector("#"+id));
const rightPositionValues=["rightXValue","rightYValue","rightZValue"].map(id=>document.querySelector("#"+id));
function updateRightMirror(){
  const pitch=Number(pitchInput.value)*Math.PI/180;
  const yaw=Number(yawInput.value)*Math.PI/180;
  const origin=new THREE.Vector3(...rightPositionInputs.map(input=>Number(input.value)));
  const distance=3.2;
  const target=new THREE.Vector3(
    origin.x + Math.sin(yaw)*distance,
    origin.y - Math.sin(pitch)*distance,
    origin.z - Math.cos(yaw)*Math.cos(pitch)*distance
  );
  mirrorCamera.position.copy(origin);
  mirrorCamera.lookAt(target);
  pitchValue.value=pitchInput.value+"°";
  yawValue.value=yawInput.value+"°";
  rightPositionInputs.forEach((input,i)=>rightPositionValues[i].value=Number(input.value).toFixed(2)+" m");
}

// Front down-facing camera: mounted above the windshield and aimed over the bumper.
const frontPitchInput=document.querySelector("#frontPitch");
const frontPitchValue=document.querySelector("#frontPitchValue");
const frontPositionInputs=["frontX","frontY","frontZ"].map(id=>document.querySelector("#"+id));
const frontPositionValues=["frontXValue","frontYValue","frontZValue"].map(id=>document.querySelector("#"+id));
function updateFrontMirror(){
  const pitch=Number(frontPitchInput.value)*Math.PI/180;
  const origin=new THREE.Vector3(...frontPositionInputs.map(input=>Number(input.value)));
  const distance=3.7;
  const target=new THREE.Vector3(
    origin.x,
    origin.y - Math.sin(pitch)*distance,
    origin.z - Math.cos(pitch)*distance
  );
  frontMirrorCamera.position.copy(origin);
  frontMirrorCamera.lookAt(target);
  frontPitchValue.value=frontPitchInput.value+"°";
  frontPositionInputs.forEach((input,i)=>frontPositionValues[i].value=Number(input.value).toFixed(2)+" m");
}

function resize(){
  const a=mainHost.clientWidth,b=mainHost.clientHeight;
  mainRenderer.setSize(a,b,false);mainCamera.aspect=a/Math.max(b,1);mainCamera.updateProjectionMatrix();
  const c=mirrorHost.clientWidth,d=mirrorHost.clientHeight;
  mirrorRenderer.setSize(c,d,false);mirrorCamera.aspect=c/Math.max(d,1);mirrorCamera.updateProjectionMatrix();
  const e=frontMirrorHost.clientWidth,f=frontMirrorHost.clientHeight;
  frontMirrorRenderer.setSize(e,f,false);frontMirrorCamera.aspect=e/Math.max(f,1);frontMirrorCamera.updateProjectionMatrix();
}
if ("ResizeObserver" in window) {
  new ResizeObserver(resize).observe(mainHost);
  new ResizeObserver(resize).observe(mirrorHost);
  new ResizeObserver(resize).observe(frontMirrorHost);
} else {
  window.addEventListener("resize",resize);
}
resize();

pitchInput.addEventListener("input",updateRightMirror);
yawInput.addEventListener("input",updateRightMirror);
rightPositionInputs.forEach(input=>input.addEventListener("input",updateRightMirror));
frontPitchInput.addEventListener("input",updateFrontMirror);
frontPositionInputs.forEach(input=>input.addEventListener("input",updateFrontMirror));
document.querySelector("#reset").addEventListener("click",()=>{
  pitchInput.value="58";yawInput.value="18";frontPitchInput.value="68";
  ["1.22","2.92","-1.25"].forEach((v,i)=>rightPositionInputs[i].value=v);
  ["0","3.08","-2.05"].forEach((v,i)=>frontPositionInputs[i].value=v);
  updateRightMirror();updateFrontMirror();
});
updateRightMirror();
updateFrontMirror();

const settingsOutput=document.querySelector("#settingsOutput");
const exportSettingsButton=document.querySelector("#exportSettings");
const copySettingsButton=document.querySelector("#copySettings");
function buildCalibrationSettings(){
  const rightPosition=rightPositionInputs.map(input=>Number(input.value));
  const frontPosition=frontPositionInputs.map(input=>Number(input.value));
  return {
    format:"toe3-volcano-mirror-calibration",
    status:"visual_prototype_values_not_game_verified",
    front_down:{
      localPosition:frontPosition,
      localEuler:[Number(frontPitchInput.value),0,0],
      fieldOfView:68
    },
    right_down:{
      localPosition:rightPosition,
      localEuler:[Number(pitchInput.value),Number(yawInput.value),0],
      fieldOfView:62
    },
    note:"Values are calibrated against the simplified demo truck, not the actual TOE3 Volcano vehicle prefab."
  };
}
exportSettingsButton.addEventListener("click",()=>{
  settingsOutput.value=JSON.stringify(buildCalibrationSettings(),null,2);
  copySettingsButton.disabled=false;
});
copySettingsButton.addEventListener("click",async()=>{
  if(!settingsOutput.value) return;
  try{
    await navigator.clipboard.writeText(settingsOutput.value);
    copySettingsButton.textContent="Nusxalandi";
  }catch(error){
    settingsOutput.focus();
    settingsOutput.select();
    copySettingsButton.textContent="Matnni belgilang";
  }
});

function animate(){
  requestAnimationFrame(animate);
  for(const w of wheels) w.rotation.x += 0.001;
  mainRenderer.render(scene,mainCamera);
  mirrorRenderer.render(scene,mirrorCamera);
  frontMirrorRenderer.render(scene,frontMirrorCamera);
}
animate();
