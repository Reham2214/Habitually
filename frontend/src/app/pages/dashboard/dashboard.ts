import { Component, inject, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { DashboardService, DashboardResponse, RecentDay } from '../../services/dashboard.service';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.scss'
})
export class Dashboard implements OnInit {

  private dashboardService = inject(DashboardService);
  private cdr = inject(ChangeDetectorRef);

  dashboard: DashboardResponse | null = null;

  ngOnInit(): void {
    this.loadDashboard();
  }

  isLoading = true;
  errorMessage = '';

  loadDashboard(): void {
    this.isLoading = true;
    this.dashboardService.getDashboard().subscribe({
      next: (response) => {
        this.dashboard = response;
        this.isLoading = false;
        this.cdr.markForCheck();
      },
      error: (error) => {
        console.error('Error loading dashboard:', error);
        this.isLoading = false;
        this.cdr.markForCheck();
      }
    });
  }

  getDayClass(day: RecentDay): string {

    if (day.evaluation === 1) {
      return 'green-day';
    }

    if (day.evaluation === 2) {
      return 'yellow-day';
    }

    if (day.evaluation === 3) {
      return 'red-day';
    }

    return 'current-day';
  }

  getDayLabel(day: RecentDay): string {

    if (day.evaluation === 1) return 'Good';
    if (day.evaluation === 2) return 'Average';
    if (day.evaluation === 3) return 'Difficult';

    return 'Not evaluated';
  }
}