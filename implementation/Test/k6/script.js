import {URL} from 'https://jslib.k6.io/url/1.0.0/index.js';
import {randomString} from "https://jslib.k6.io/k6-utils/1.1.0/index.js";
import http from 'k6/http';
import crypto from 'k6/crypto';
import {check} from 'k6';

export let options = {
    scenarios: {
        burst: {
            executor: 'per-vu-iterations',
            vus: __ENV.PAR,
            iterations: 1
        },
        cont: {
            executor: 'constant-vus',
            vus: __ENV.PAR,
            duration: '180s'
        },
    },
    summaryTimeUnit: 'ms'
}

if (__ENV.SCENARIO === 'cont') {
    delete options.scenarios.burst;
} else {
    delete options.scenarios.cont
}

export default function () {
    const authServer = 'https://localhost:44320';
    const redirect_uri = 'https://localhost:44346/login';
    const client_id = 'management';
    const scope = 'openid offline_access profile';
    const username = 'admin';
    const password = 'Passwd1!';

    let raw_config = http.get(authServer + '/.well-known/openid-configuration');
    let config = JSON.parse(raw_config.body);

    // generate code_verifier and code_challenge for PKCE
    let code_verifier = randomString(128);
    let code_challenge = base64URLEncode(crypto.sha256(code_verifier, 'base64url'));

    const auth_url = new URL(config.authorization_endpoint);
    auth_url.searchParams.append('response_type', 'code');
    auth_url.searchParams.append('client_id', client_id);
    auth_url.searchParams.append('redirect_uri', redirect_uri);
    auth_url.searchParams.append('scope', scope);
    auth_url.searchParams.append('code_challenge', code_challenge);
    auth_url.searchParams.append('code_challenge_method', 'S256');
    const res = http.get(auth_url.toString());

    let loginFormData = {
        response_type: 'code',
        code_challenge_method: 'S256',
        username,
        password,
        client_id,
        redirect_uri,
        scope,
        code_challenge,
    };

    let auth_response = http.post(res.url, loginFormData, {redirects: 0});
    let response_url = new URL(auth_response.headers.Location);
    let response_code = response_url.searchParams.get('code');

    let tokenFormData = {
        grant_type: 'authorization_code',
        code: response_code,
        redirect_uri: redirect_uri,
        code_verifier: code_verifier,
        client_id: client_id
    }

    let tokenResponse = http.post(config.token_endpoint, tokenFormData);

    let tokens = JSON.parse(tokenResponse.body);
    check(tokens, {
        'access token present': (t) => !!t.access_token,
        'refresh token present': (t) => !!t.refresh_token,
        'identity token present': (t) => !!t.id_token,
    });
}

function base64URLEncode(str) {
    return str.toString('base64')
        .replace(/\+/g, '-')
        .replace(/\//g, '_')
        .replace(/=/g, '');
}

export function handleSummary(data) {
    let failedChecks = data.root_group.checks.filter(c => c.fails > 0).map(c => `${c.name} ${c.fails} / ${c.passes + c.fails} failed`);
    let outfile = __ENV.PAR + '.csv';
    let fullFile = `${__ENV.SCENARIO}-${__ENV.PAR}.json`;
    let duration = data.metrics.iteration_duration.values
    let wait = data.metrics.http_req_waiting.values
    let iterations = data.metrics.iterations.values.count
    let csvLine = [iterations, ' ', duration.min, duration.max, duration.avg, duration.med, duration['p(90)'], duration['p(95)'],
        ' ', wait.min, wait.max, wait.avg, wait.med, wait['p(90)'], wait['p(95)']].join(',');
    let output = {
        'stdout': failedChecks.length === 0 ? "all checks passed\n" : "some checks failed\n",
        'stderr': failedChecks.join("\n"),
    };
    output[fullFile] = JSON.stringify(data);
    output[outfile] = csvLine;
    return output
}