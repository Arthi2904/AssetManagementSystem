import { HttpClient } from '@angular/common/http';
import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { environment } from '../../environments/environment';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import Swal from 'sweetalert2';

@Component({
  selector: 'app-add-asset',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './add-asset.html',
  styleUrl: './add-asset.css',
})
export class AddAsset implements OnInit{

  isEditMode: boolean = false;
   loggedInUser: string = '';
  loggedInRole: string = '';

  constructor(private http: HttpClient, private router : Router,private cdr : ChangeDetectorRef) {
      const nav = this.router.getCurrentNavigation();
  const state = nav?.extras.state as any;

if (state?.asset) {
  this.isEditMode = true;

  this.assetForm = {
    ...state.asset,
    categoryId: state.asset.categoryId || 0,
    purchaseDate: state.asset.purchaseDate
      ? state.asset.purchaseDate.split('T')[0]
      : ''
     
  };
  console.log(this.assetForm);
 
}
  }
ngOnInit(): void {
     this.loggedInUser = localStorage.getItem('userName') || '';
  this.loggedInRole = localStorage.getItem('role') || '';
}
  openForm: boolean = false;

  assetForm = {
    assetId: 0,
    assetName: '',
    categoryId: 0,
    purchaseDate: '',
    price: 0,
    assetStatus: '',
    createdBy: ''
  };

  loading = false;

  saveAsset() {

  const url = `${environment.apiUrl}/AssetManagement`;

  if (this.isEditMode) {

    this.http.put(`${url}/${this.assetForm.assetId}`, this.assetForm)
      .subscribe({
        next: () => {

          Swal.fire({
            icon: 'success',
            title: 'Updated!',
            text: 'Asset updated successfully'
          });

          this.router.navigate(['assets']);
        },
        error: (err) => {
          Swal.fire('Error', err.error?.message || 'Update failed', 'error');
        }
      });

  } else {

    this.http.post(url, this.assetForm).subscribe({
      next: () => {

        Swal.fire({
          icon: 'success',
          title: 'Success!',
          text: 'Asset added successfully'
        });

        this.resetForm();
        this.router.navigate(['assets']);
      },

      error: (err) => {
        Swal.fire('Error', err.error?.message || 'Create failed', 'error');
      }
    });
  }
}
  resetForm() {
    this.assetForm = {
      assetId: 0, 
      assetName: '',
      categoryId: 0,
      purchaseDate: '',
      price: 0,
      assetStatus: '',
      createdBy: ''
    };
  }
  closeForm() {
    this.router.navigate(['dashboard/assets']);
  }
}