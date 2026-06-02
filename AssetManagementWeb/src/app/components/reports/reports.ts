import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';

@Component({
  selector: 'app-reports',
  imports: [CommonModule, FormsModule, ReactiveFormsModule],
  templateUrl: './reports.html',
  styleUrl: './reports.css',
})
export class Reports implements OnInit{
  loggedInUser: string = '';
  loggedInRole: string = '';
  ngOnInit () : void
  {
       this.loggedInUser = localStorage.getItem('userName') || '';
       this.loggedInRole = localStorage.getItem('role') || '';
  }
}
