
const baseUrl=`https://localhost:7080/Ispit`;
//ovo je samo jedna prodavnica
export class Prodavnica{

    constructor(container,prodavnicaId,prodavnicaNaslov){
        this.container=container;
        this.prodavnicaId=prodavnicaId
        this.prodavnicaNaslov=prodavnicaNaslov;
        this.brend=null;
        this.velicina=null;
        this.cenaOd=0;
        this.cenaDo=0;
    }
    async crtaj(){
        //prvoPravimo tri deteta

        const naslov_div=this.napraviDiv(this.container,"naslov_div");
        const akcija_div=this.napraviDiv(this.container,"akcija_div");
        const kupovina_div=this.napraviDiv(this.container,"kupovina_div");

        //crtanje naslova

        this.napraviLabel(naslov_div,"Prod_Naslov",this.prodavnicaNaslov);
        //akciju cu preskocim mnoogo me mrz uvatio
        //samo cu je nacrtam
        this.napraviLabel(akcija_div,"Prod_Akcija","Akcijaa");

        await this.crtajKupovinu(kupovina_div);

        
        
    }

    async crtajKupovinu(container){
        const levaKupovina=this.napraviDiv(container,"kupovina_levo");
        const desnaKupovina=this.napraviDiv(container,"kupovina_desno");

        const dugme=await  this.crtajLevo(levaKupovina);

        dugme.addEventListener("click",async ()=>{
            await this.crtajDesno(desnaKupovina);
        });
    
        //await crtajDesno(container)
    }
    async crtajLevo(container){
        //dodajemo dva deteta diva jedan za inpute i labele a drugi za dugme
        const input_and_label=this.napraviDiv(container,"input_and_label");
     
        
        const labeli=["Brend:","Velicina:","CenaOd:","CenaDo:"];
        var i=0;
        var input_field=[];
        for(var a of labeli){
            input_field[i]=this.napraviDiv(input_and_label,`input_field`);
            this.napraviLabel(input_field[i],"input_field_label",a);
            i+=1;
        }
        var dodatSelect =this.dodajSelect(input_field[0],`input_field_input`);
        this.brend=dodatSelect;

        await this.dodajBrendove(dodatSelect,this.prodavnicaId);
        var selectVelicina=this.dodajSelect(input_field[1],`input_field_input`);
        this.velicina=selectVelicina;
        this.cenaOd=this.dodajInput(input_field[2],`input_field_input`,`number`);
        this.cenaDo=this.dodajInput(input_field[3],`input_field_input`,`number`);
        this.dodajVelicina(selectVelicina);

        const dugme=this.dodajDugme(input_and_label,`button_find`,"Nadji");
        return dugme;

    }
    async crtajDesno(container){
        while(container.firstChild){
            container.removeChild(container.firstChild);
        }
        const cenaOdVrednost = this.cenaOd.value || 0;
        const cenaDoVrednost = this.cenaDo.value || 999999;  // neki razumno veliki broj kao "bez gornje granice"

        const params = new URLSearchParams({
            velicina: this.velicina.value,
            cenaOd: cenaOdVrednost,
            cenaDo: cenaDoVrednost
        });

        const url = `${baseUrl}/VratiSveArtikleIzProdavnice/${this.prodavnicaId}/${this.brend.value}?${params}`;

        const response = await fetch(url);
        if(!response.ok){
            console.error("Los fetch");
            return;
        }
        const a = await response.json();
        
        for (var artikal of a) {
            const art=this.napraviDiv(container,"artikl");
            this.crtajArtikl(
                art,
                artikal.odeca.sifraModela,
                artikal.odeca.slika,
                artikal.odeca.cena,
                artikal.brojArtikla
            );
        }
    }
    crtajArtikl(container,sifraMod,slika,cena,kolicina){
        this.napraviLabel(container,`kupovinaLab`,sifraMod);
        this.napraviLabel(container,`kupovinaLab`,slika);
        this.napraviLabel(container,`kupovinaLab`,cena);
        this.napraviLabel(container,`kupovinaLab`,`Kolicina:${kolicina}`);
        
        dugme=this.dodajDugme(container,`kupi_dugme`,`kupi`);
        dugme.addEventListener("click",()=>{
            const url = `${baseUrl}//${this.prodavnicaId}`;
        });
    }
    async dodajBrendove(dodatSelect,storeId){
        const response=await fetch(`${baseUrl}/VratiSveBrendove/${storeId}`);
        if(!response.ok){
            console.error(`Los fetch`);
        }
        const brendovi=await response.json();

        for(var a of brendovi){
           var x= this.dodajOption(dodatSelect,a.id,a.nazivBrenda);
        }
    }
    dodajVelicina(select){
        const velicine=["S","M","L"];
        for(var a of velicine){
            this.dodajOption(select,a,a);
        }
    }
   //helperMetode
    napraviDiv(container,clasa){
        const elem=document.createElement("div");
        elem.classList.add(clasa);
        container.appendChild(elem);
        return elem;
    }
    napraviLabel(container,clasa,textContnent){
        const elem=document.createElement("label");
        elem.classList.add(clasa);
        elem.textContent=textContnent;
        container.appendChild(elem);
        return elem;

    }
    dodajInput(container,clasa,tip){
        const elem=document.createElement("input");
        elem.classList.add(clasa);
        elem.type=tip;
        container.appendChild(elem);
        return elem;
    }
    dodajOption(select,value,textContent){
        const elem=document.createElement("option");
        elem.value=value;
        elem.textContent=textContent;
        select.appendChild(elem);

        return elem;
    }

    dodajSelect(container,clasa){
        const elem=document.createElement("select");
        elem.classList.add(clasa);
        container.appendChild(elem);
        return elem;
    }
    dodajDugme(container,clasa,textContent){
        const elem=document.createElement("button");
        elem.classList.add(clasa);
        elem.textContent=textContent;
        container.appendChild(elem);
        return elem;
    }



}