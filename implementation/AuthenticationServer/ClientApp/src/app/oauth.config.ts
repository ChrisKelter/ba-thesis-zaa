import {AuthConfig} from 'angular-oauth2-oidc';
import {environment} from '../environments/environment';

export const authConfig: AuthConfig = {
  issuer: 'https://localhost:5001',
  redirectUri: 'https://localhost:5001/index.html',
  loginUrl: 'https://localhost:5001/Pkce/authorize',
  clientId: 'management',
  responseType: 'code',
  showDebugInformation: !environment.production,
};
