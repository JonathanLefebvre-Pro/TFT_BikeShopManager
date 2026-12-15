import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

// Generic error page (unknown route, access refused...).
// It deliberately never tells why the page is unavailable : details could help to bypass the block.
@Component({
  imports: [RouterLink],
  selector: 'app-error-handler-page',
  styleUrl: './error-handler-page.scss',
  templateUrl: './error-handler-page.html',
})
export class ErrorHandlerPage {}
