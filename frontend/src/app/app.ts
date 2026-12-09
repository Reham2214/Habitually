
import { Component, OnInit, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';

@Component({
  selector: 'app-root',
  standalone: true,
  templateUrl: './app.html',
  styleUrl: './app.scss'
})
export class App implements OnInit {

  message = signal('Connecting...');

  constructor(private http: HttpClient) {}

  ngOnInit(): void {
    this.http.get<{ message: string }>('http://localhost:5180/api/test')
      .subscribe({
        next: (response) => {
          this.message.set(response.message);
        },
        error: (error) => {
          console.error('API Error:', error);
          this.message.set('Failed to connect to the API.');
        }
      });
  }
}
