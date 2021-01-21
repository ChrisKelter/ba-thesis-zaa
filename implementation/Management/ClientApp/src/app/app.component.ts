import {Component} from '@angular/core';
import {AuthenticationService} from "./auth/authentication.service";

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.css']
})
export class AppComponent {
  title = 'AuthenticationService';
  constructor(private authService: AuthenticationService) {
  }

  public doLogin() {
    this.authService.login();
  }
}
