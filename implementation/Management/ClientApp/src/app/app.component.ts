import {Component, OnInit} from '@angular/core';
import {AuthenticationService} from "./auth/authentication.service";
import {Router} from "@angular/router";

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.css']
})
export class AppComponent implements OnInit{
  title = 'AuthenticationService';
  constructor(private authService: AuthenticationService,
              private router: Router) {
  }

  ngOnInit(): void {
    this.goToSecuredOrTryLoginCodeFlow();
  }

  private goToSecuredOrTryLoginCodeFlow(): void {
    if (this.authService.isAuthenticated()) {
      this.router.navigate(['/secured'], {replaceUrl: true});
    } else {
      this.authService.tryLoginCodeFlow();
    }
  }



  public doLogin() {
    this.authService.login(true);
  }
}
