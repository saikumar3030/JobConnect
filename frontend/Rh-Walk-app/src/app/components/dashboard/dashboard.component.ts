import { Component, OnInit, ViewChild, AfterViewInit } from '@angular/core';
import { MatTableDataSource } from '@angular/material/table';
import { MatPaginator } from '@angular/material/paginator';
import { MatSort } from '@angular/material/sort';
import { Router } from '@angular/router';
import { MatDialog } from '@angular/material/dialog';
import { MatSnackBar } from '@angular/material/snack-bar';
import { CommonModule } from '@angular/common';

import { AuthService } from '../../services/auth.service';
import { JobService } from '../../services/Job.service';
import { CompanyService } from '../../services/Company.service';
import { ConfirmDialogComponent } from '../confirm-dialog/confirm-dialog.component';

import { MatToolbarModule } from '@angular/material/toolbar';
import { MatButtonModule } from '@angular/material/button';
import { MatTableModule } from '@angular/material/table';
import { MatPaginatorModule } from '@angular/material/paginator';
import { MatInputModule } from '@angular/material/input';
import { MatIconModule } from '@angular/material/icon';
import { MatSortModule } from '@angular/material/sort';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  templateUrl: './dashboard.component.html',
  styleUrls: ['./dashboard.component.css'],
  imports: [
    CommonModule,
    MatToolbarModule,
    MatButtonModule,
    MatTableModule,
    MatPaginatorModule,
    MatInputModule,
    MatIconModule,
    MatSortModule
  ]
})
export class DashboardComponent implements OnInit, AfterViewInit {
  userRole = '';
  CompanysDataSource = new MatTableDataSource<any>();
  JobsDataSource = new MatTableDataSource<any>();

  JobsDisplayedColumns: string[] = ['name', 'Company', 'length', 'JobCategory', 'actions'];

  @ViewChild('JobsPaginator') JobsPaginator!: MatPaginator;
  @ViewChild('JobsSort') JobsSort!: MatSort;

  constructor(
    private authService: AuthService,
    private JobService: JobService,
    private CompanyService: CompanyService,
    private router: Router,
    private dialog: MatDialog,
    private snackBar: MatSnackBar
  ) {}

  ngOnInit(): void {
    this.userRole = this.authService.getUserRoles().join(', ') || 'Unknown';
    this.loadJobs();

  }

  ngAfterViewInit(): void {
    this.JobsDataSource.paginator = this.JobsPaginator;

    // Optional: Set sorting if needed
    this.JobsDataSource.sort = this.JobsSort;
  }

  loadJobs(): void {
    this.JobService.getAllJobs().subscribe(Jobs => {
      this.JobsDataSource.data = Jobs;
      this.JobsDataSource.sort = this.JobsSort;
    });
  }

  applyJobFilter(event: Event): void {
    const value = (event.target as HTMLInputElement).value.trim().toLowerCase();
    this.JobsDataSource.filter = value;
  }

  logout(): void {
    this.authService.logout();
    this.router.navigate(['/login']);
  }

  addJob(): void {
    this.router.navigate(['/Jobs/add']);
  }

  goToUploadImage(): void {
    this.router.navigate(['/images/add']);
  }

  editJob(Job: any): void {
    this.router.navigate(['/Jobs/edit', Job.id]);
  }

  goToCompany(): void {
    this.router.navigate(['/Company-management']);
  }



  deleteJob(Job: any): void {
    const dialogRef = this.dialog.open(ConfirmDialogComponent, {
      data: {
        title: 'Delete Job',
        message: `Are you sure you want to delete the Job "${Job.name}"?`
      }
    });

    dialogRef.afterClosed().subscribe(confirmed => {
      if (confirmed) {
        this.JobService.deleteJob(Job.id).subscribe(() => {
          this.loadJobs();
          this.showSuccessMessage('Job deleted successfully.');
        });
      }
    });
  }

  showSuccessMessage(message: string): void {
    this.snackBar.open(message, 'Close', {
      duration: 3000,
      verticalPosition: 'top'
    });
  }
}

