import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { NgApexchartsModule } from 'ng-apexcharts';
import { DashboardService } from '../../core/services/dashboard.service';

@Component({
  selector: 'app-reports',
  standalone: true,
  imports: [CommonModule, MatCardModule, MatTableModule, MatButtonModule, MatIconModule, NgApexchartsModule],
  template: `
    <h1>Reports</h1>
    <div class="card-grid">
      <mat-card>
        <mat-card-header><mat-card-title>Department Summary</mat-card-title></mat-card-header>
        <mat-card-content>
          <table mat-table [dataSource]="deptData" class="full-width">
            <ng-container matColumnDef="name"><th mat-header-cell *matHeaderCellDef>Department</th><td mat-cell *matCellDef="let d">{{d.departmentName}}</td></ng-container>
            <ng-container matColumnDef="total"><th mat-header-cell *matHeaderCellDef>Total</th><td mat-cell *matCellDef="let d">{{d.totalAmount | currency}}</td></ng-container>
            <ng-container matColumnDef="avg"><th mat-header-cell *matHeaderCellDef>Average</th><td mat-cell *matCellDef="let d">{{d.averageAmount | currency}}</td></ng-container>
            <ng-container matColumnDef="count"><th mat-header-cell *matHeaderCellDef>Count</th><td mat-cell *matCellDef="let d">{{d.totalExpenses}}</td></ng-container>
            <ng-container matColumnDef="budget"><th mat-header-cell *matHeaderCellDef>Budget</th><td mat-cell *matCellDef="let d">{{d.budgetLimit | currency}}</td></ng-container>
            <tr mat-header-row *matHeaderRowDef="deptColumns"></tr>
            <tr mat-row *matRowDef="let row; columns: deptColumns;"></tr>
          </table>
        </mat-card-content>
      </mat-card>

      <mat-card>
        <mat-card-header><mat-card-title>Top Spenders</mat-card-title></mat-card-header>
        <mat-card-content>
          <table mat-table [dataSource]="topSpenders" class="full-width">
            <ng-container matColumnDef="name"><th mat-header-cell *matHeaderCellDef>Name</th><td mat-cell *matCellDef="let s">{{s.fullName}}</td></ng-container>
            <ng-container matColumnDef="dept"><th mat-header-cell *matHeaderCellDef>Dept</th><td mat-cell *matCellDef="let s">{{s.departmentName}}</td></ng-container>
            <ng-container matColumnDef="total"><th mat-header-cell *matHeaderCellDef>Total Spent</th><td mat-cell *matCellDef="let s">{{s.totalSpent | currency}}</td></ng-container>
            <ng-container matColumnDef="count"><th mat-header-cell *matHeaderCellDef>Count</th><td mat-cell *matCellDef="let s">{{s.expenseCount}}</td></ng-container>
            <tr mat-header-row *matHeaderRowDef="spenderColumns"></tr>
            <tr mat-row *matRowDef="let row; columns: spenderColumns;"></tr>
          </table>
        </mat-card-content>
      </mat-card>
    </div>
  `
})
export class ReportsComponent implements OnInit {
  deptData: any[] = [];
  topSpenders: any[] = [];
  deptColumns = ['name', 'total', 'avg', 'count', 'budget'];
  spenderColumns = ['name', 'dept', 'total', 'count'];

  constructor(private dashboardService: DashboardService) {}

  ngOnInit() {
    this.dashboardService.getDepartmentSummary().subscribe(d => this.deptData = d);
    this.dashboardService.getTopSpenders(10).subscribe(d => this.topSpenders = d);
  }
}
