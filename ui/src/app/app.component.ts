import { Component, HostListener, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'bps-root',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './app.component.html'
})
export class AppComponent implements OnDestroy {
  quotes = [
    { text: 'The greatest wealth is health.', author: 'Virgil' },
    { text: 'Take care of your body. It is the only place you have to live.', author: 'Jim Rohn' },
    { text: 'A healthy outside starts from the inside.', author: 'Robert Urich' },
    { text: 'Your body hears everything your mind says. Stay positive.', author: 'Naomi Judd' }
  ];
  quoteIndex = 0;
  authMode: 'signin' | 'signup' = 'signin';
  authOpen = false;
  submitted = false;
  private readonly quoteTimer = window.setInterval(() => {
    this.quoteIndex = (this.quoteIndex + 1) % this.quotes.length;
  }, 3500);

  get quote() {
    return this.quotes[this.quoteIndex];
  }

  setAuthMode(mode: 'signin' | 'signup'): void {
    this.authMode = mode;
    this.submitted = false;
  }

  openAuth(mode: 'signin' | 'signup'): void {
    this.setAuthMode(mode);
    this.authOpen = true;
  }

  closeAuth(): void {
    this.authOpen = false;
  }

  @HostListener('document:keydown.escape')
  onEscape(): void {
    this.closeAuth();
  }

  submitAuth(): void {
    this.submitted = true;
  }

  ngOnDestroy(): void {
    window.clearInterval(this.quoteTimer);
  }
}
