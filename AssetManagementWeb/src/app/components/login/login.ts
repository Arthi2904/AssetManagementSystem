import { HttpClient } from '@angular/common/http';
import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { environment } from '../../environments/environment';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';

@Component({
  selector: 'app-login',
  imports: [CommonModule, FormsModule, ReactiveFormsModule],
  templateUrl: './login.html',
  styleUrl: './login.css',
})
export class Login {

  userName: string = '';
  userPassword: string = '';
  errorMessage: string = '';

  constructor(
    private http: HttpClient,
    private router: Router
  ) {}

  login() {

    const payload = {
      userName: this.userName,
      userPassword: this.userPassword
    };

    const url = `${environment.apiUrl}/Login/login`;

    this.http.post<any>(url, payload).subscribe({

      next: (res) => {

        console.log(res);

        localStorage.setItem('token', res.token);
        localStorage.setItem('role', res.role);
        localStorage.setItem('userName', res.userName);

        // redirect
          this.router.navigate(['dashboard/dashboard-details']);
      },

      error: (err) => {

        console.error(err);

        this.errorMessage =
          err?.error?.message || 'Login failed';
      }
    });
  }
}