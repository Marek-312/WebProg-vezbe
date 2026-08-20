import { Riba } from "./Riba.js";

export class Akvarijum{
    constructor(){
        this.listaRezervoara=[];
        this.listaRiba=[];
    }

    dodajRibu(riba){
        this.listaRiba.push(riba);

        document.querySelectorAll(".lista_riba").forEach(x=>{
            let opcija = document.createElement("option");
            
            opcija.innerHTML=riba.ime;
            opcija.value=riba.id;
            x.appendChild(opcija);
        })

    }
    crtaj(host){
        var hostZaRibice = document.createElement("div");
        hostZaRibice.className="div_ribice";
        host.appendChild(hostZaRibice);

        var hostZaRezervoare = document.createElement("div");
        hostZaRezervoare.classList.add("div_rezervoari");
        host.appendChild(hostZaRezervoare);

        this.crtajUnosRibica(hostZaRibice);

        this.listaRezervoara.forEach(rez=>{
            rez.crtaj(hostZaRezervoare);
        })
    }

    crtajUnosRibica(host){
        let naslov = document.createElement("h3");
        naslov.innerHTML="Riba";
        host.appendChild(naslov);

        //vrsta
        let boxUnos= document.createElement("div");
        boxUnos.className="box_unos";

        let labelaVrsta = document.createElement("label");
        labelaVrsta.innerHTML="Vrsta:";
        boxUnos.appendChild(labelaVrsta);

        let poljeVrsta = document.createElement("input");
        boxUnos.appendChild(poljeVrsta);

        host.appendChild(boxUnos);


        //masa
        boxUnos= document.createElement("div");
        boxUnos.className="box_unos";

        let labelaMasa = document.createElement("label");
        labelaMasa.innerHTML="Masa:";
        boxUnos.appendChild(labelaMasa);

        let poljeMasa = document.createElement("input");
        poljeMasa.type="number";
        boxUnos.appendChild(poljeMasa);

        host.appendChild(boxUnos);

        //brojKomada

        boxUnos= document.createElement("div");
        boxUnos.className="box_unos";

        let labelaStarost = document.createElement("label");
        labelaStarost.innerHTML="Starost:";
        boxUnos.appendChild(labelaStarost);

        let poljeStarost = document.createElement("input");
        poljeStarost.type="number";
        boxUnos.appendChild(poljeStarost);

        host.appendChild(boxUnos);

        let dugmeDodaj = document.createElement("button");
        dugmeDodaj.innerHTML="Dodaj";

        host.appendChild(dugmeDodaj);

        let obj = this;
        dugmeDodaj.onclick= async function() {

            let vrsta = poljeVrsta.value;
            let masa = poljeMasa.value;
            let starost = poljeStarost.value;

            let rez = await fetch("https://localhost:7248/Akvarijum/DodavanjeRibe",{
                method: "POST",
                headers:{
                    "Accept": "application/json",
                    "Content-Type": "application/json"
                },
                body:JSON.stringify({
                        "vrsta": vrsta,
                        "masa": masa,
                        "starost": starost
                })
            });
            if(rez.status ==200){
                let dodataRiba = await rez.json();
                console.log(this);
                obj.dodajRibu(new Riba(dodataRiba.id, dodataRiba.vrsta));

            //to do: dodati ribu u listu ribica
            }
        }
    }
           
}