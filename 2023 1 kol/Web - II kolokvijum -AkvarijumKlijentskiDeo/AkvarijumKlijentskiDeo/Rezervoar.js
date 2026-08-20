import { RibeURezervoaru } from "./RibeURezervoaru.js";

export class Rezervoar{
    constructor(id, naziv, maxKapacitet, listaRiba, akv){
        this.id=id;
        this.naziv=naziv;
        this.maxKapacitet=maxKapacitet;
        this.akvarijum = akv;
        this.teloTabele = undefined;

        this.listRibaURezervoar=[];

        listaRiba.forEach(r=>{
            this.listRibaURezervoar.push(new RibeURezervoaru(r.idSpoja,r.nazivRibe,r.brojKomada, r.masa));
        })

        console.log(this.listRibaURezervoar);
    }

    crtaj(host){

        let glavniKontejner = document.createElement("div");
        glavniKontejner.className="div_rezervoar";
        host.appendChild(glavniKontejner);

        let labelImeRez = document.createElement("h2");
        labelImeRez.innerHTML=this.naziv+"("+this.maxKapacitet+")";
        glavniKontejner.appendChild(labelImeRez);

        let divZajedno = document.createElement("div");
        divZajedno.className="div_zajedno";
        glavniKontejner.appendChild(divZajedno);

        let divPrikaz = document.createElement("div");
        divPrikaz.classList.add("div_prikaz");
        divZajedno.appendChild(divPrikaz);

        let divUnos = document.createElement("div");
        divUnos.classList.add("div_unos");
        divZajedno.appendChild(divUnos);

        this.crtajTabelu(divPrikaz);
        this.crtajDeoZaUnos(divUnos);
    }

    crtajTabelu(host){

        let tabela = document.createElement("table");
        host.appendChild(tabela);
        let zaglavlje = document.createElement("thead");
        tabela.appendChild(zaglavlje);

        let nizNaslova=["Vrsta", "Br komada", "Masa", ""];

        nizNaslova.forEach(el=>{

            let t = document.createElement("th");
            t.innerHTML=el;
            zaglavlje.appendChild(t);
        })

        this.teloTabele = document.createElement("tbody");
        tabela.appendChild(this.teloTabele);

        this.listRibaURezervoar.forEach(rur =>{

            this.crtajRed(rur);
        })
        

    }

    crtajRed(rur){
        let red = document.createElement("tr");
            this.teloTabele.appendChild(red);

            let vrsta = document.createElement("td");
            vrsta.innerHTML=rur.nazivRibe;
            red.appendChild(vrsta);

            vrsta = document.createElement("td");
            vrsta.innerHTML=rur.brKomada;
            red.appendChild(vrsta);

            vrsta = document.createElement("td");
            vrsta.innerHTML=rur.masa;
            red.appendChild(vrsta);

            let dugmeIzmeni = document.createElement("button");
            dugmeIzmeni.innerHTML="Izmeni";
            red.appendChild(dugmeIzmeni);
    }

    crtajDeoZaUnos(host){

        let naslovLab= document.createElement("h4");
        naslovLab.innerHTML="Dodavanje u rezervoar";
        host.appendChild(naslovLab);

        let box = document.createElement("div");
        box.className="box_unos";
        host.appendChild(box);

        let labRiba = document.createElement("label");
        labRiba.innerHTML="Riba:";
        box.appendChild(labRiba);

        let selectRiba = document.createElement("select");
        selectRiba.className="lista_riba";
        box.appendChild(selectRiba);

        this.akvarijum.listaRiba.forEach(el=>{
            let opcija = document.createElement("option");
            opcija.innerHTML=el.ime;
            opcija.value=el.id;
            selectRiba.appendChild(opcija);
        })

        // broj komada 
        box = document.createElement("div");
        host.appendChild(box);
        box.className="box_unos";

        let labBrKomada = document.createElement("label");
        labBrKomada.innerHTML="Broj komada:";
        box.appendChild(labBrKomada);

        let poljeBrojKomada = document.createElement("input");
        poljeBrojKomada.type="number";
        box.appendChild(poljeBrojKomada);

        // masa
        box = document.createElement("div");
        host.appendChild(box);
        box.className="box_unos";

        let labMasa = document.createElement("label");
        labMasa.innerHTML="Masa:";
        box.appendChild(labMasa);

        let poljeMasa = document.createElement("input");
        poljeMasa.type="number";
        box.appendChild(poljeMasa);


        // datum
        box = document.createElement("div");
        host.appendChild(box);
        box.className="box_unos";

        let labDatum = document.createElement("label");
        labDatum.innerHTML="Datum:";
        box.appendChild(labDatum);

        let poljeDatum = document.createElement("input");
        poljeDatum.type="date";
        box.appendChild(poljeDatum);

        let dugmeDodaj = document.createElement("button");
        dugmeDodaj.innerHTML="Dodaj ribu u rez";
        host.appendChild(dugmeDodaj);

        dugmeDodaj.onclick = async() => await this.dodajURezervoar(selectRiba.value,
            poljeBrojKomada.value, new Date(poljeDatum.value).toISOString(),
             poljeMasa.value);
        

    }

    async dodajURezervoar(ribaId, brojKomada, datum, masa){

        let rez = await fetch(`https://localhost:7248/Akvarijum/DodavanjeRibeURezervoar/${this.id}/${ribaId}/${brojKomada}/${datum}/${masa}`,
            {
                method:"POST",
                headers:{
                    "Accept": "application/json",
                    "Content-Type": "application/json"
                }
            });
        
            if(rez.status==200){
                let data = await rez.json();
                console.log(this.teloTabele);
                this.crtajRed(new RibeURezervoaru(data.id, data.nazivRibe, data.brojKomada, data.masa),);
            }
            else{
                let data = await rez.text();
                alert(data);
            }
        

    }
}