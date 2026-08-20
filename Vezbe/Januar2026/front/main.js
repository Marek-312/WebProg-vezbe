import {CelaProdavnica} from "./CelaProdavnica.js"

const noviKontejner=document.createElement("div");
noviKontejner.classList.add("GlavniDiv");
document.body.appendChild(noviKontejner);
var prod=new CelaProdavnica(noviKontejner);

await prod.crtaj();