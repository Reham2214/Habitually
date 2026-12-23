
import { Component, inject, OnInit, ChangeDetectorRef } from '@angular/core';
import {
  FormBuilder,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';

import { ChallengeService } from '../../services/challenge.service';
import { HabitService, HabitResponse } from '../../services/habit.service';

@Component({
  selector: 'app-my-challenge',
  standalone: true,
  imports: [ReactiveFormsModule],
  templateUrl: './my-challenge.html'
})
export class MyChallenge implements OnInit {

  private fb = inject(FormBuilder);
  private challengeService = inject(ChallengeService);
  private habitService = inject(HabitService);
  private cdr = inject(ChangeDetectorRef);

  habits : HabitResponse[] =[];
  habitsToFollow: number[] = [];
  habitsToAvoid: number[] = [];

  customHabitName = '';

  durations = [7, 14, 30, 60, 90];

  isCustomDuration = false;

  isSaving = false;

  successMessage = '';
  errorMessage = '';

  today = this.getTodayDate();

  challengeForm = this.fb.group({

    name: ['', [
      Validators.required,
      Validators.maxLength(150)
    ]],

    description: ['', [
      Validators.maxLength(500)
    ]],

    startDate: [this.today, [
      Validators.required
    ]],

    durationDays: [60, [
      Validators.required,
      Validators.min(1),
      Validators.max(365)
    ]]

  });

  ngOnInit(): void {
    this.loadHabits();
  }

  loadHabits(): void {
    this.habitService.getPredefinedHabits().subscribe({
      next: (data) => {
        this.habits = data;
        this.cdr.markForCheck();
      },
      error: (error) => {
        console.error('Error loading habits:', error);
      }
    });
  }

  toggleHabit(habitId: number, isBuild: boolean, event: Event) : void{
    const isChecked = (event.target as HTMLInputElement).checked;
    const selectedHabits = isBuild ? this.habitsToFollow : this.habitsToAvoid;
    
    if(isChecked){
        selectedHabits.push(habitId)
    }
    else{
      const index = selectedHabits.indexOf(habitId)
      if (index !== -1) {
      selectedHabits.splice(index, 1);
      }
    }
  }

  get buildHabits() : HabitResponse[]{
    return this.habits.filter(h => h.type === 1)
  }

  get avoidHabits() : HabitResponse[]{
    return this.habits.filter(h => h.type === 2)
  }

  // Get today's date in YYYY-MM-DD format
  private getTodayDate(): string {

    const date = new Date();

    const year = date.getFullYear();

    const month = String(
      date.getMonth() + 1
    ).padStart(2, '0');

    const day = String(
      date.getDate()
    ).padStart(2, '0');

    return `${year}-${month}-${day}`;
  }


  // Select a predefined duration
  selectDuration(days: number): void {

    this.isCustomDuration = false;

    this.challengeForm.patchValue({
      durationDays: days
    });

  }


  // Select custom duration
  selectCustomDuration(): void {

    this.isCustomDuration = true;

    this.challengeForm.patchValue({
      durationDays: 1
    });

  }


  // Calculate the end date
  get endDatePreview(): string {

    const startDate =
      this.challengeForm.controls.startDate.value;

    const duration =
      this.challengeForm.controls.durationDays.value;

    if (!startDate || !duration || duration < 1) {
      return '';
    }

    const date = new Date(`${startDate}T00:00:00`);

    date.setDate(date.getDate() + duration - 1);

    return date.toLocaleDateString('en-US', {
      month: 'short',
      day: 'numeric',
      year: 'numeric'
    });

  }


  // Submit the challenge
  onSubmit(): void {

    this.successMessage = '';
    this.errorMessage = '';

    if (this.challengeForm.invalid) {

      this.challengeForm.markAllAsTouched();

      return;
    }

    const formValue = this.challengeForm.getRawValue();

    const request = {
      name: formValue.name!.trim(),
      description: formValue.description?.trim() || null,
      startDate: formValue.startDate!,
      durationDays: Number(formValue.durationDays),
      habitsToFollow: this.habitsToFollow,
      habitsToAvoid: this.habitsToAvoid
    };

    this.isSaving = true;

    this.challengeService.createChallenge(request).subscribe({

      next: (response) => {

        this.isSaving = false;

        this.successMessage =
          `Challenge "${response.name}" was created successfully!`;

        this.challengeForm.reset({
          name: '',
          description: '',
          startDate: this.today,
          durationDays: 60
        });

        this.isCustomDuration = false;
        this.habitsToFollow = [];
        this.habitsToAvoid = [];

      },

      error: (error) => {

        this.isSaving = false;

        this.errorMessage =
          error.error?.title ||
          error.error ||
          'Something went wrong. Please try again.';

      }

    });

  }

  addCustomHabit(type : number){
    this.habitService.createCustomHabit({name: this.customHabitName, type : type}).subscribe(
      {
        next : (habit) =>{
          this.habits.push(habit)
          this.customHabitName = ''
          this.cdr.detectChanges();
        },
        error : (error) => {
        console.error('Error creating custom habit:', error);
        } 
      }
    )
  }
}