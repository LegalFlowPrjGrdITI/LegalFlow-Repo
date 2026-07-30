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
    path:"case-details/:id",
    
    loadComponent:()=>import("./Components/case-details/case-detail.component").then(m=>m.CaseDetailComponent)
    

},

// {
//     path:"case-details/:id",
    
//     loadComponent:()=>import("./Components/case-view/case-view").then(m=>m.CaseDetailComponent)
//     ,

// },


{
    path:"add-case",
        loadComponent:()=>import("./Components/add-case/add-case").then(m=>m.AddCaseComponent)


},

{
    path:"edit-case/:id",
        loadComponent:()=>import("./Components/add-case/add-case").then(m=>m.AddCaseComponent)


},
{
    path:"not-found",
        loadComponent:()=>import("./Components/not-found-page/not-found-page").then(m=>m.NotFoundPage)


}


];
