import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Component, NgZone } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { AuthenticationService } from '../authentication-service/authentication.service';
import { PostAccount } from './post-account';
import { RegistrationFormGroup } from './registration-form-group';
import { NgFor, NgIf } from '@angular/common';
import { ReactiveFormsModule } from '@angular/forms';
import { MatSnackBar } from '@angular/material/snack-bar';
import { MatError, MatFormField, MatLabel } from '@angular/material/form-field';
import { MasterLayoutComponent } from '../../master-layout/master-layout.component';
import { MatButtonModule } from '@angular/material/button';
import { MatInputModule } from '@angular/material/input';

@Component({
  selector: 'app-registration',
  templateUrl: './registration.component.html',
  styleUrls: ['./registration.component.scss'],
  standalone: true,
  imports: [
    NgIf,
    NgFor,
    MatButtonModule,
    ReactiveFormsModule,
    MatFormField,
    MatLabel,
    MatError,
    MatInputModule,
    RouterLink,
    MasterLayoutComponent
  ]
})
export class RegistrationComponent {
  public formGroup = new RegistrationFormGroup();
  public messages: string[] = [];

  constructor(
    private _httpClient: HttpClient,
    private _router: Router,
    private _authenticationService: AuthenticationService,
    private _zone: NgZone,
    private _snackBar: MatSnackBar,
  ) {
  }

  public get isAuthenticated(): boolean {
    return this._authenticationService.isAuthenticated;
  }

  public onRegisterClick() {
    if (this.formGroup.valid) {
      this.messages = ["Creating account ..."];
      const postUser: PostAccount = {
        username: this.formGroup.username.value,
        emailAddress: this.formGroup.emailAddress.value,
        password: this.formGroup.password.value
      };

      // Create the user account.
      this._httpClient.post(`/apiv1/accounts`, postUser).toPromise().then(() => {
        // Log the user in automatically.
        this._authenticationService.login(this.formGroup.emailAddress.value, this.formGroup.password.value).then(() => {
          // Navigate to the profile page to send the confirmation email.
          this._zone.run(() => { this._router.navigate([`/accounts/profile`], { queryParams: { confirm: "true" } }) });
        }, (_errorResponse: HttpErrorResponse) => {
          this.messages = [..._errorResponse.error];
        });
      }, (_errorResponse: HttpErrorResponse) => {
        if (_errorResponse.status === 503) {
          this.messages = [];
          this._snackBar.open("The game is currently unavailable. Please try again later.", "", { duration: 5000 });
        }else if(_errorResponse.status === 409) { // Conflict
          const errors: string[] = _errorResponse.error;

          if (errors.some(_x => _x.startsWith('Email'))) {
            this.formGroup.emailAddress.setErrors({
              ...this.formGroup.emailAddress.errors,
              duplicate: true
            });
            this.formGroup.emailAddress.markAsTouched();
          }

          if (errors.some(_x => _x.startsWith('Username'))) {
            this.formGroup.username.setErrors({
              ...this.formGroup.username.errors,
              duplicate: true
            });
            this.formGroup.username.markAsTouched();
          }
        }
        else {
          this.messages = [..._errorResponse.error];
        }
      });
    }
  }
}
