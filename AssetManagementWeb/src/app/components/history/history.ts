import { HttpClient } from '@angular/common/http';
import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { environment } from '../../environments/environment';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';

@Component({
  selector: 'app-history',
  imports: [CommonModule, FormsModule, ReactiveFormsModule],
  templateUrl: './history.html',
  styleUrl: './history.css',
})
export class History implements OnInit {
  loggedInUser: string = '';
  loggedInRole: string = '';
  constructor(private http: HttpClient, private cdr: ChangeDetectorRef, private router: Router) {}

  ngOnInit(): void {
     this.loggedInUser = localStorage.getItem('userName') || '';
  this.loggedInRole = localStorage.getItem('role') || '';
    this.getAssets();
  }
allAsset: any[] = [];


 getAssets() {

  const url = `${environment.apiUrl}/AssignAsset/assignment-history`

  this.http.get<any>(url).subscribe({
    next: (res) => {

      this.allAsset = res?.data ?? [];
      //console.log(res);
      this.cdr.detectChanges();
    },

    error: (err) => console.error(err)
  });
}
 trackById(index: number, item: any): any {
    return item.id; // change if your API uses different key
  }
}
