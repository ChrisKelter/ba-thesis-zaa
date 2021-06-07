import { URL } from 'https://jslib.k6.io/url/1.0.0/index.js';
import { randomString } from "https://jslib.k6.io/k6-utils/1.1.0/index.js";
import http from 'k6/http';
import crypto from 'k6/crypto';
import { sleep } from 'k6';

export let options = {
    scenarios: {
        example_scenario: {
            // name of the executor to use
            executor: 'shared-iterations',
            // common scenario configuration
            startTime: '10s',
            gracefulStop: '5s',
            env: { EXAMPLEVAR: 'testing' },
            tags: { example_tag: 'testing' },
            // executor-specific configuration
            vus: 10,
            iterations: 200,
            maxDuration: '10s',
        },
    }
}

export default function () {
    let raw_config = http.get('https://localhost:44320/.well-known/openid-configuration');
    let config = JSON.parse(raw_config.body);
    
    // generate code_verifier and code_challenge for PKCE
    var code_verifier = base64URLEncode(randomString(128));
    let code_challenge  = base64URLEncode(crypto.sha256(code_verifier, 'base64url'));
    
    const auth_url = new URL(config.authorization_endpoint);
    auth_url.searchParams.append('response_type', 'code');
    auth_url.searchParams.append('client_id', 'management');
    //auth_url.searchParams.append('state', 'TElOR05tNzE5UEwwakdyZEh6MGIwTUV6WG8yR01WZzZ4Wlo5cHVDWVcuTXZ4');
    auth_url.searchParams.append('redirect_uri', 'https://localhost:44346/login');
    auth_url.searchParams.append('scope', 'openid offline_access profile');
    auth_url.searchParams.append('code_challenge', code_challenge);
    auth_url.searchParams.append('code_challenge_method', 'S256');
    //auth_url.searchParams.append('nonce', 'ElOR05tNzE5UEwwakdyZEh6MGIwTUV6WG8yR01WZzZ4Wlo5cHVDWVcuTXZ4');
    const res = http.get(auth_url.toString());

    let loginFormData = {
        response_type : 'code',
        client_id: 'management',
        redirect_uri: 'https://localhost:44346/login',
        scope: 'openid offline_access profile',
        code_challenge: code_challenge,
        code_challenge_method: 'S256',
        username: 'admin',
        password: 'Passwd1!'
    };
    
    let auth_response = http.post(res.url, loginFormData);
    let response_url = new URL(auth_response.url);
    let response_code = response_url.searchParams.get('code');
    
    let tokenFormData = {
        grant_type: 'authorization_code',
        code: response_code,
        redirect_uri: 'https://localhost:44346/login',
        code_verifier: code_verifier,
        client_id: 'management'
    }
    
    let tokenResponse = http.post(config.token_endpoint, tokenFormData);
    /*let tokens = JSON.parse(tokenResponse.body);
    console.log(tokenResponse);
    
    console.log('ACCESS');
    console.log(tokens.access_token);
    console.log('ID');
    console.log(tokens.id_token);
    console.log('REFRESH');
    console.log(tokens.refresh_token);
    
    http.get('http://test.k6.io');
    sleep(1);*/
    
    
}

function base64URLEncode(str) {
    return str.toString('base64')
        .replace(/\+/g, '-')
        .replace(/\//g, '_')
        .replace(/=/g, '');
}