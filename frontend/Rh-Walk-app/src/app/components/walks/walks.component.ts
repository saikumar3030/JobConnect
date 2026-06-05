import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { JobService } from '../../services/Job.service';
import { CompanyService } from '../../services/Company.service';
import { JobCategoryService } from '../../services/JobCategory.service';
import { CommonModule } from '@angular/common';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatButtonModule } from '@angular/material/button';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';

@Component({
  selector: 'app-Jobs',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatButtonModule
  ],
  templateUrl: './Jobs.component.html',
  styleUrls: ['./Jobs.component.css']
})
export class JobsComponent implements OnInit {
  JobForm!: FormGroup;
  isEditMode = false;
  JobId!: string;

  difficulties: any[] = [];
  Companys: any[] = [];
JobMessage: any;

  constructor(
    private fb: FormBuilder,
    private JobService: JobService,
    private CompanyService: CompanyService,
    private JobCategoryService: JobCategoryService,
    private router: Router,
    private route: ActivatedRoute,
    private snackBar: MatSnackBar,
  ) {}

  ngOnInit(): void {
    this.JobForm = this.fb.group({
      name: ['', Validators.required],
      description: ['', Validators.required],
      lengthInKm: ['', [Validators.required, Validators.min(0.1)]],
      JobImageUrl: [''],
      JobCategoryId: ['', Validators.required],
      CompanyId: ['', Validators.required]
    });

    this.loadCompanys();
    this.loadDifficulties();

    this.route.paramMap.subscribe(params => {
      const id = params.get('id');
      if (id) {
        this.isEditMode = true;
        this.JobId = id;
        this.loadJob(id);
      }
    });
  }

  loadCompanys(): void {
    this.CompanyService.getAllCompanys().subscribe(Companys => {
      this.Companys = Companys;
    });
  }

  loadDifficulties(): void {
    this.JobCategoryService.getAllDifficulties().subscribe(difficulties => {
      this.difficulties = difficulties;
    });
  }

  loadJob(id: string): void {
    this.JobService.getJobById(id).subscribe(Job => {
      this.JobForm.patchValue({
        name: Job.name,
        description: Job.description,
        lengthInKm: Job.lengthInKm,
        JobImageUrl: Job.JobImageUrl,
        JobCategoryId: Job.JobCategoryId,
        CompanyId: Job.CompanyId
      });
    });
  }

  onSubmit(): void {
    if (this.JobForm.invalid) {
      this.JobMessage = 'Please correct the errors in the form.'; // Inline message
      return;
    }

    const JobData = this.JobForm.value;

    if (this.isEditMode) {
      this.JobService.updateJob(this.JobId, JobData).subscribe({
        next: () => {
          this.JobMessage = '';
          this.snackBar.open('Job updated successfully!', 'Close', {
            duration: 3000,
            verticalPosition: 'top',
            horizontalPosition: 'center'
          });
          this.router.navigate(['/dashboard'], { state: { successMessage: 'Job updated successfully!' } });
        },
        error: (err) => {
          console.error('Update failed:', err);
          this.JobMessage = 'Failed to update Job. Please try again.';
          this.snackBar.open('Failed to update Job.', 'Close', {
            duration: 4000,
            verticalPosition: 'top',
            horizontalPosition: 'center'
          });
        }
      });
    } else {
      this.JobService.addJob(JobData).subscribe({
        next: () => {
          this.JobMessage = '';
          this.snackBar.open('Job added successfully!', 'Close', {
            duration: 3000,
            verticalPosition: 'top',
            horizontalPosition: 'center'
          });
          this.router.navigate(['/dashboard'], { state: { successMessage: 'Job added successfully!' } });
        },
        error: (err) => {
          console.error('Add failed:', err);
          this.JobMessage = 'Failed to add Job. Please try again.';
          this.snackBar.open('Failed to add Job.', 'Close', {
            duration: 4000,
            verticalPosition: 'top',
            horizontalPosition: 'center'
          });
        }
      });
    }
  }

  goBack(): void {
    this.router.navigate(['/dashboard']);
  }
}
