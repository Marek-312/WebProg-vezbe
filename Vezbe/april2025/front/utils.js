export class Utils{
    
    static napraviDivElement(container,klasa){
        var noviDiv=document.createElement("div");
        noviDiv.classList.add(klasa);
        container.appendChild(noviDiv);
        return noviDiv;
    }
    static dodajLabel(container,klasa,textValue){
        var noviLabel=document.createElement("label");
        noviLabel.classList.add(klasa);
        noviLabel.textContent=textValue;
        container.appendChild(noviLabel);

        return noviLabel;
    }
    static dodajInput(container,klasa){
        var noviLabel=document.createElement("input");
        noviLabel.classList.add(klasa);
        noviLabel.type="number";
        container.appendChild(noviLabel);

        return noviLabel;
    }
    static dodajSelect(container,klasa){
        var noviLabel=document.createElement("select");
        noviLabel.classList.add(klasa);
        container.appendChild(noviLabel);

        return noviLabel;
    }
    static dodajOption(container,value,text){
        var noviLabel=document.createElement("option");
        noviLabel.textContent=text;
        noviLabel.value=value;
        container.appendChild(noviLabel);
          
        return noviLabel;
    }
    static dodajButton(container,klasa,text){
         var noviLabel=document.createElement("button");
        noviLabel.textContent=text;
        noviLabel.classList.add(klasa);
        container.appendChild(noviLabel);
          
        return noviLabel;
    }
}