import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface HabitResponse {
  id: number;
  name: string;
  type: number;
}
export interface CreateCustomHabitRequest {
  name: string;
  type: number;
}
@Injectable({
    providedIn: 'root'
})

export class HabitService {
    private http = inject(HttpClient);

    private apiUrl = 'http://localhost:5180/api/habits'

    getPredefinedHabits() : Observable<HabitResponse[]>{
        return this.http.get<HabitResponse[]>(
            `${this.apiUrl}/predefined`
        )
    }

    createCustomHabit(request: CreateCustomHabitRequest) : Observable<HabitResponse>{
        return this.http.post<HabitResponse>(
            `${this.apiUrl}/custom`, request
        )
    }
}