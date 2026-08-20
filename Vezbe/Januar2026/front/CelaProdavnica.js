const baseUrl=`https://localhost:7080/Ispit`;
import {Prodavnica} from "./utils.js"
export class CelaProdavnica{
    constructor(container){
        this.container=container;

    }
    async crtaj(){
        const response=await fetch(`${baseUrl}/VratiSveProdavnice`);
        const prodavnice=await response.json();
        for(var a of prodavnice){
            const noviDiv=this.napraviDiv(this.container,"CelaProdavnica_div");
            var prod=new Prodavnica(noviDiv,a.id,a.nazivProdavnice);
            await prod.crtaj();
        }
    }
    napraviDiv(container,clasa){
        const elem=document.createElement("div");
        elem.classList.add(clasa);
        container.appendChild(elem);
        return elem;
    }
}