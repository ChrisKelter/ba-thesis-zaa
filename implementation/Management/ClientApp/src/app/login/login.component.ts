import { Component, OnInit } from '@angular/core';
import {AuthenticationService} from '../auth/authentication.service';
import {ActivatedRoute, Router} from '@angular/router';

@Component({
  selector: 'app-login',
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.css']
})
export class LoginComponent implements OnInit {
  remember = false;
  loginFailed = false;
  tryWindows = true;

  constructor(private authService: AuthenticationService,
              private router: Router) { }

  async ngOnInit(): Promise<void> {
    await this.navigateToSecuredPagesIfLoggedIn();
    await this.doLoginCodeFlowIfCodeIsInParam();
  }

  private async navigateToSecuredPagesIfLoggedIn(): Promise<void> {
    this.authService.isAuthorized().subscribe(async auth => {
      if (auth) {
        await this.router.navigate(['/secured'], {replaceUrl: true});
      }
    });
  }

  private doLoginCodeFlowIfCodeIsInParam(): void {
    this.authService.tryLoginCodeFlow()
      .then(() => {
        this.navigateToSecuredPagesIfLoggedIn().then();
      })
      .catch(() => this.loginFailed = true);
  }

  public async doLogin(): Promise<void> {
    await this.authService.login(this.remember, this.tryWindows);
  }
}
