import { Utils } from "./utils.js";
import { Silos } from "./Silos.js";
const baseUrl='https://localhost:7080/Ispit/';
export class Fabrika{
    constructor(container,fabrikaId,fabrikaName){
        this.container=container;
        this.fabrikaId=fabrikaId;
        this.fabrikaName=fabrikaName;
    }
    async crtaj(){
        this.container.innerHTML='';
        //imamo dva diva jedan za silose i jedan za     meni levi
        var silosDiv=Utils.napraviDivElement(this.container,"silosDiv");
        
        //meni
        var meni=Utils.napraviDivElement(this.container,"meni");
        var inputILabeli=Utils.napraviDivElement(meni,"inputILabeli");

        var labels=Utils.napraviDivElement(inputILabeli,"labels");

        Utils.dodajLabel(labels,"labele","Silos:");
        Utils.dodajLabel(labels,"labele","Kolicina:");

        var inputs=Utils.napraviDivElement(inputILabeli,"inputs");
        const select=Utils.dodajSelect(inputs,"inputi");
        const input=Utils.dodajInput(inputs,"inputi");
        const response=await fetch(`${baseUrl}VratiSveSiloseUFabrici/${this.fabrikaId}`);

        if(!response.ok){
            console.error();
        }

        const silosi=await response.json();

        for(var a of silosi){
            Utils.dodajOption(select,a.silosi.id,a.silosi.naziv);
            var sil=new Silos(silosDiv,a.silosi.id,a.silosi.naziv,a.silosi.kapacitet,a.popunjenostUTonama);   
            sil.crtaj();
        }

        var dugem=Utils.dodajButton(meni,"dugme","Sipaj u silos");

        dugem.addEventListener("click", async () => {
            const response = await fetch(
                `${baseUrl}SipiUSilos/${input.value}/${select.value}/${this.fabrikaId}`,
                { method: "POST" }
            );

            if (!response.ok) {
                alert("Ne moze se dodati ta kolicina");
            }
            await this.crtaj();
        });
    }

}