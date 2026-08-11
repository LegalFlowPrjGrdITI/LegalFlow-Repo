import { Component } from '@angular/core';
import { RouterOutlet } from "@angular/router";
import { Navbar } from "../../components/navbar/navbar";
import { Sidebar } from "../../../../shared/components/sidebar/sidebar";

@Component({
  selector: 'app-client-layout',
  imports: [RouterOutlet, Navbar, Sidebar],
  templateUrl: './client-layout.html',
  styleUrl: './client-layout.css',
})
export class ClientLayout {}
