import { HttpClient } from '@angular/common/http';
import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { environment } from '../../environments/environment';
import Swal from 'sweetalert2';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';

@Component({
  selector: 'app-add-users',
  imports: [CommonModule,FormsModule,ReactiveFormsModule],
  templateUrl: './add-users.html',
  styleUrl: './add-users.css',
})
export class AddUsers implements OnInit{
  loggedInUser: string = '';
  loggedInRole: string = '';
  isEditMode: boolean = false;
 
  constructor(private http: HttpClient, private router : Router, private cdr : ChangeDetectorRef) {
      const nav = this.router.getCurrentNavigation();
  const state = nav?.extras.state as any;

  if (state?.user) {
    this.isEditMode = true;

    this.assetForm = {
      ...state.user,
      userPassword: '',
      confirmPassword: ''
    };
  }
  }
  ngOnInit(): void{
     this.loggedInUser = localStorage.getItem('userName') || '';
  this.loggedInRole = localStorage.getItem('role') || '';
  }

  openForm: boolean = false;

  assetForm = {
    userId: '',
    userName: '',
    userGender: '',
    userRole: '',
    userStatus: '',
    userPassword: '',
    confirmPassword: ''  
  };

  loading = false;

 addUser() {
  if (this.isEditMode) {

    const payload: any = { ...this.assetForm };

    delete payload.confirmPassword;

    // if password is empty → don't send it
    if (!payload.userPassword) {
      delete payload.userPassword;
    } else {
      if (payload.userPassword !== this.assetForm.confirmPassword) {
        Swal.fire({
          icon: 'error',
          title: 'Password Mismatch',
          text: 'Password and Confirm Password do not match'
        });
        return;
      }
    }

    this.http.put(`${environment.apiUrl}/Users/${payload.userId}`, payload)
      .subscribe({
        next: () => {
          Swal.fire('Updated!', 'User updated successfully', 'success');
          this.router.navigate(['users']);
        },
        error: (err) => {
          Swal.fire('Error', err.error?.message || 'Update failed', 'error');
        }
      });

    return;
  }

  // ========================
  // ADD MODE
  // ========================
  if (this.assetForm.userPassword !== this.assetForm.confirmPassword) {
    Swal.fire({
      icon: 'error',
      title: 'Password Mismatch',
      text: 'Password and Confirm Password do not match'
    });
    return;
  }

  const payload = { ...this.assetForm };
 // delete payload.confirmPassword;

  this.http.post(`${environment.apiUrl}/Users`, payload)
    .subscribe({
      next: () => {
        Swal.fire('Success', 'User created successfully', 'success');
        this.resetForm();
        this.router.navigate(['users']);
      },
      error: (err) => {
        Swal.fire('Error', err.error?.message || 'Create failed', 'error');
      }
    });
}
 //<b>Details:</b> <pre>${JSON.stringify(err.error, null, 2)}</pre>
  resetForm() {
  //  this.loading = false;
    this.assetForm = {
      userId: '',
      userName: '',
      userGender: '',
      userRole: '',
      userStatus: '',
      userPassword: '',
      confirmPassword: ''  
    };
  }
  closeForm() {
    this.router.navigate(['dashboard/users']);
  }
}

