import { Component, OnInit } from '@angular/core';
import {AuthenticationService} from "../auth/authentication.service";
import {ActivatedRoute, Router} from "@angular/router";

@Component({
  selector: 'app-login',
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.css']
})
export class LoginComponent implements OnInit {
  remember: boolean = false;
  loginFailed: boolean = false;

  constructor(private authService: AuthenticationService,
              private router: Router) { }

  ngOnInit(): void {
    this.navigateToSecuredPagesIfLoggedIn();
    this.doLoginCodeFlowIfCodeIsInParam();
  }

  private navigateToSecuredPagesIfLoggedIn(): void {
    if(this.authService.isAuthenticated()) {
      this.router.navigate(['/secured'], {replaceUrl: true}).then();
    }
  }

  private doLoginCodeFlowIfCodeIsInParam(): void {
    this.authService.tryLoginCodeFlow()
      .then(() => this.navigateToSecuredPagesIfLoggedIn())
      .catch(() => this.loginFailed = true);
  }

  public doLogin(): void {
    this.authService.login(this.remember);
  }
}
