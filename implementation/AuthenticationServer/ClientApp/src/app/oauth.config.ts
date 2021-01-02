import {AuthConfig} from 'angular-oauth2-oidc';
import {environment} from '../environments/environment';

export const authConfig: AuthConfig = {
  issuer: 'https://localhost:5001',
  loginUrl: 'https://localhost:5001/auth/authorize',
  tokenEndpoint: 'https://localhost:5001/auth/token',
  redirectUri: 'https://localhost:5001/login',
  clientId: 'management',
  scope: 'TODO',
  responseType: 'code',
  showDebugInformation: !environment.production,
};
