import { Akvarijum } from "./Akvarijum.js";
import { Rezervoar } from "./Rezervoar.js";
import { Riba } from "./Riba.js";

let akv = new Akvarijum();

let rezs = await fetch("https://localhost:7248/Akvarijum/PreuzmiRezervoare");
let rezData = await rezs.json();

let ribes = await fetch("https://localhost:7248/Akvarijum/PreuzmiSveRibe");
let ribeData = await ribes.json();

for(let r of rezData){
    akv.listaRezervoara.push( new Rezervoar(r.id, r.sifra, r.kapacitet, r.ribe, akv));
}

for(let r of ribeData){
    akv.dodajRibu(new Riba(r.id, r.vrsta));
}

akv.crtaj(document.body);