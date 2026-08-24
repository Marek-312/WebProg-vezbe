import { Utils } from "./utils.js";
const baseUrl='https://localhost:7080/Ispit/';
export class Silos{
    constructor(container,silosId,silosName,kapacitet,popunjenost){
        this.container=container;
        this.silosId=silosId;
        this.silosName=silosName;
        this.kapacitet=kapacitet;
        this.popunjenost=popunjenost;
    }
    async crtaj(){
        var silosINameIpopunjenost=Utils.napraviDivElement(this.container,"SilosAndName");
        var naziv=Utils.dodajLabel(silosINameIpopunjenost,"nameLabel",this.silosName);
        var popunjenost=Utils.dodajLabel(silosINameIpopunjenost,"nameLabel",`${this.kapacitet*(this.popunjenost/100)}/${this.kapacitet}t`);
        var ceoSilos=Utils.napraviDivElement(silosINameIpopunjenost,"CeoSilos");
        var polaSilos=Utils.napraviDivElement(ceoSilos,"polaSilos");
        this.popunjenost=this.popunjenost;
        polaSilos.style.height=`${this.popunjenost}%`;
    }
}