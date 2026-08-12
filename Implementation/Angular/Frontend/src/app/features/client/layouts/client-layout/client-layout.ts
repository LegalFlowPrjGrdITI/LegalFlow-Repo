import { Component } from '@angular/core';
import { RouterOutlet } from "@angular/router";
import { Sidebar } from "../../../../shared/components/sidebar/sidebar";
import { Navbar } from '../../../../shared/components/navbar/navbar';

@Component({
  selector: 'app-client-layout',
  imports: [RouterOutlet, Navbar, Sidebar],
  templateUrl: './client-layout.html',
  styleUrl: './client-layout.css',
})
export class ClientLayout {}
