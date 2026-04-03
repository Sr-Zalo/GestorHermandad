import { Component } from '@angular/core';
import { Router, RouterModule } from '@angular/router';
import { CommonModule } from '@angular/common';

@Component({
    selector: 'app-sidenav',
    standalone: true,
    imports: [CommonModule, RouterModule],
    templateUrl: './sidenav.component.html',
    styleUrl: './sidenav.component.scss'
})
export class SidenavComponent {
    isCollapsed = false;

    constructor(private router: Router) {}

    toggle() {
        this.isCollapsed = !this.isCollapsed;
    }

    navigate(path: string) {
        this.router.navigate([path]);
    }
}