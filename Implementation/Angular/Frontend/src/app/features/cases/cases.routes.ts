import { Routes } from "@angular/router";

export const casesRoutes:Routes = [
{
    path:"case-details",
    
    loadComponent:()=>import("./Components/case-details/case-detail.component").then(m=>m.CaseDetailComponent)
    ,

}

];
