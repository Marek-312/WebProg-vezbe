import { Fabrika } from "./Fabrika.js";
import { Utils } from "./utils.js";
const baseUrl='https://localhost:7080/Ispit/';
export class Fabrike{
    constructor(container){
        this.container=container;
    }
    async crtaj(){
       this.container.innerHTML='';
        var response=await fetch(`${baseUrl}VratiSveFabrike`);
        if(!response.ok){
            console.error();
        }
        var fabrike=await response.json();
        for(var a of fabrike ){
            var noviDiv=Utils.napraviDivElement(this.container,"Fabrika");
            var novaFabrika=new Fabrika(noviDiv,a.id,a.naziv);
            novaFabrika.crtaj();
        }

    }
}