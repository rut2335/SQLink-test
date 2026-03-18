import { ApplicationConfig, provideZonelessChangeDetection } from '@angular/core'; // הפונקציה הנכונה לגרסה שלך
import { provideRouter } from '@angular/router';
import { routes } from './app.routes';
import { provideHttpClient } from '@angular/common/http';

export const appConfig: ApplicationConfig = {
  providers: [
    provideZonelessChangeDetection(), // אומר לאנגולר: אל תחפש את Zone.js!
    provideRouter(routes),
    provideHttpClient()
  ]
};