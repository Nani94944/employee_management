import { Component, OnInit } from '@angular/core';
import { Department } from '../../../models/department.model';
import { DepartmentService } from '../../../services/department.service';
import { Router } from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import { NgxSpinnerService } from 'ngx-spinner';

@Component({
  selector: 'app-department-list',
  templateUrl: './department-list.component.html',
  styleUrls: ['./department-list.component.css']
})
export class DepartmentListComponent implements OnInit {
  departments: Department[] = [];
  currentPage = 1;
  itemsPerPage = 10;

  constructor(
    private departmentService: DepartmentService,
    private router: Router,
    private toastr: ToastrService,
    private spinner: NgxSpinnerService
  ) { }

  ngOnInit(): void {
    this.loadDepartments();
  }

  loadDepartments(): void {
    this.spinner.show();
    this.departmentService.getAllDepartments().subscribe(
      (departments) => {
        this.departments = departments;
        this.spinner.hide();
      },
      (error) => {
        this.toastr.error('Failed to load departments');
        this.spinner.hide();
      }
    );
  }

  editDepartment(id: number): void {
    this.router.navigate(['/departments/edit', id]);
  }

  viewDepartment(id: number): void {
    this.router.navigate(['/departments', id]);
  }

  deleteDepartment(id: number): void {
    if (confirm('Are you sure you want to delete this department?')) {
      this.spinner.show();
      this.departmentService.deleteDepartment(id).subscribe(
        () => {
          this.toastr.success('Department deleted successfully');
          this.loadDepartments();
        },
        (error) => {
          this.toastr.error('Failed to delete department');
          this.spinner.hide();
        }
      );
    }
  }
}
