#!/bin/sh

# generate certificates for system test
name=zaa.sign
openssl req -x509 -sha256 -nodes -newkey rsa:4096 -keyout $name.key -days 365 -out $name.cer -subj '/CN=ZAA Signing' 2> /dev/null
openssl pkcs12 -export -nodes -inkey $name.key -in $name.cer -out $name.pfx -passout pass:
printf "Signing Cert "
openssl x509 -in $name.cer -noout -fingerprint | sed 's/\://g'
rm $name.key $name.cer 

name=zaa.enc
openssl req -x509 -sha256 -nodes -newkey rsa:4096 -keyout $name.key -days 365 -out $name.cer -subj '/CN=ZAA Encryption' 2> /dev/null
openssl pkcs12 -export -nodes -inkey $name.key -in $name.cer -out $name.pfx -passout pass:
printf "Encryption Cert "
openssl x509 -in $name.cer -noout -fingerprint | sed 's/\://g'
rm $name.key $name.cer
