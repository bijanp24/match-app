import { Component, OnInit } from '@angular/core';
import { MenuItem } from 'primeng/api';

@Component({
  selector: 'app-root',
  templateUrl: './app.html',
  standalone: false,
  styleUrl: './app.scss'
})
export class App implements OnInit {
  menuItems: MenuItem[] = [];

  ngOnInit() {
    this.menuItems = [
      {
        label: 'Home',
        icon: 'pi pi-home',
        routerLink: ['/']
      },
      {
        label: 'Users',
        icon: 'pi pi-users',
        routerLink: ['/users']
      },
      {
        label: 'Matches',
        icon: 'pi pi-heart',
        routerLink: ['/matches']
      }
    ];
  }
}
