import { HttpClient } from '@angular/common/http';
import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { environment } from '../../environments/environment';
import Swal from 'sweetalert2';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';

@Component({
  selector: 'app-add-category',
  imports: [CommonModule, ReactiveFormsModule, FormsModule],
  templateUrl: './add-category.html',
  styleUrl: './add-category.css',
})
export class AddCategory implements OnInit{

  isEditMode: boolean = false;
  
  loggedInUser: string = '';
  loggedInRole: string = '';

  constructor(private http: HttpClient, private router : Router, private cdr : ChangeDetectorRef) {}

  ngOnInit(): void {
    this.loggedInUser = localStorage.getItem('userName') || '';
  this.loggedInRole = localStorage.getItem('role') || '';
  }

  openForm: boolean = false;

  assetForm = {
    categoryId: '',
    categoryName: '',
  };

  loading = false;

 addCategory() {

  const payload = { ...this.assetForm };

  this.http.post(`${environment.apiUrl}/CategoryManagement`, payload)
    .subscribe({
      next: () => {
        Swal.fire('Success', 'Category created successfully', 'success');
        this.resetForm();
        this.router.navigate(['categories']);
      },
      error: (err) => {
        Swal.fire('Error', err.error?.message || 'Create failed', 'error');
      }
    });
}
  resetForm() {

    this.assetForm = {
      categoryId: '',
      categoryName: '', 
    };
  }
  closeForm() {
    this.router.navigate(['dashboard/categories']);
  }
}


