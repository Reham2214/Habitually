import { Component, inject, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';

import {
  DailyTrackingService,
  DailyTrackingResponse,
  DailyHabitResponse
} from '../../services/daily-tracking.service';

@Component({
  selector: 'app-daily-tracking',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './daily-tracking.html'
})
export class DailyTracking implements OnInit {

  private dailyTrackingService = inject(DailyTrackingService);
  private cdr = inject(ChangeDetectorRef);

  tracking: DailyTrackingResponse | null = null;

  loading = true;
  errorMessage = '';

  ngOnInit(): void {
    this.loadTracking();
  }

  // Load today's tracking
  loadTracking(): void {

    this.loading = true;
    this.errorMessage = '';

    this.dailyTrackingService.getTodayTracking().subscribe({

      next: (response) => {
        this.tracking = response;
        this.loading = false;
        this.cdr.detectChanges();
      },

      error: (error) => {
        this.loading = false;

        if (error.status === 404) {
          this.errorMessage = 'You have not created a challenge yet.';
        } else {
          this.errorMessage = 'Unable to load daily tracking.';
        }
      }

    });
  }

  // Separate Build and Avoid habits
  get habitsToFollow(): DailyHabitResponse[] {
    return this.tracking?.habits.filter(
      habit => habit.habitType === 1
    ) ?? [];
  }

  get habitsToAvoid(): DailyHabitResponse[] {
    return this.tracking?.habits.filter(
      habit => habit.habitType === 2
    ) ?? [];
  }

  // Update individual habit status
  updateHabitStatus(
    habit: DailyHabitResponse,
    status: number
  ): void {

    this.dailyTrackingService.updateHabitStatus(
      habit.dailyHabitRecordId,
      status
    ).subscribe({

      next: () => {
        habit.status = status;
        this.cdr.detectChanges();
      },

      error: () => {
        this.errorMessage = 'Unable to update habit status.';
      }

    });
  }

  // Update overall day evaluation
  updateEvaluation(evaluation: number): void {

    if (!this.tracking) return;

    this.dailyTrackingService.updateEvaluation(
      this.tracking.challengeId,
      evaluation
    ).subscribe({

      next: () => {
        if (this.tracking) {
          this.tracking.evaluation = evaluation;
          this.cdr.detectChanges();
        }
      },

      error: () => {
        this.errorMessage = 'Unable to save your daily evaluation.';
      }

    });
  }
}
