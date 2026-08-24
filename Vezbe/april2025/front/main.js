import { Utils } from "./utils.js";
import { Fabrike } from "./Fabrike.js";

var GlavniDiv=Utils.napraviDivElement(document.body,"GlavniDiv");

var fabrika=new Fabrike(GlavniDiv);
fabrika.crtaj();

