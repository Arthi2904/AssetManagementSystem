import { Component, OnInit } from '@angular/core';
import { Router, RouterOutlet } from '@angular/router';

@Component({
  selector: 'app-dash-board',
  imports: [RouterOutlet],
  templateUrl: './dash-board.html',
  styleUrl: './dash-board.css',
})
export class DashBoard implements OnInit {

  constructor(private router: Router) {}

  ngOnInit(): void {}

  goToDashboard() {
    this.router.navigate(['dashboard/dashboard-details']);
  }

  goToUsers() {
    this.router.navigate(['dashboard/users']);
  }

  goToCategories() {
    this.router.navigate(['dashboard/categories']);
  }

  goToAssets() {
    this.router.navigate(['dashboard/assets']);
  }

  goToAssignAssets() {
    this.router.navigate(['dashboard/assign-assets']);
  }

  goToReturnAssets() {
    this.router.navigate(['dashboard/return-assets']);
  }

  goToHistory() {
    this.router.navigate(['dashboard/history']);
  }

  goToReports() {
    this.router.navigate(['dashboard/reports']);
  }
  goToLogout() {
    this.router.navigate(['login']);
  }
 
}