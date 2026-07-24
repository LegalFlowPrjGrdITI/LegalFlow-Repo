import { Routes } from "@angular/router";

export const casesRoutes:Routes = [

{
    path:"",
    redirectTo:"case-dashboard",
    pathMatch:"full"

},
 {
    path:"case-dashboard",
    loadComponent:()=>import("./Components/CaseDashboard/cases-dashboard.component").then(m=>m.CasesDashboardComponent)
 },   
{
    path:"case-details",
    
    loadComponent:()=>import("./Components/case-details/case-detail.component").then(m=>m.CaseDetailComponent)
    ,

},
{
    path:"add-case",
        loadComponent:()=>import("./Components/add-case/add-case").then(m=>m.AddCaseComponent)


}


];
