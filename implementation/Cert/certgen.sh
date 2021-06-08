
#!/bin/sh

# generate certificates for system test
name=zaa.sign
openssl req -x509 -sha256 -nodes -newkey rsa:4096 -keyout $name.key -days 365 -out $name.cer -subj '/CN=ZAA Signing' 2> /dev/null
openssl pkcs12 -export -nodes -inkey $name.key -in $name.cer -out $name.pfx -passout pass:
signthumb=$(openssl x509 -in $name.cer -noout -fingerprint  | sed -n 's/.*=\(.*\)/\1/p' | sed 's/://g')
echo "Signing Cert $signthumb"
rm $name.key $name.cer 

name=zaa.enc
openssl req -x509 -sha256 -nodes -newkey rsa:4096 -keyout $name.key -days 365 -out $name.cer -subj '/CN=ZAA Encryption' 2> /dev/null
openssl pkcs12 -export -nodes -inkey $name.key -in $name.cer -out $name.pfx -passout pass:
encthumb=$(openssl x509 -in $name.cer -noout -fingerprint  | sed -n 's/.*=\(.*\)/\1/p' | sed 's/://g')
echo "Encryption Cert $encthumb"
rm $name.key $name.cer

# install the certs
myStore=~/.dotnet/corefx/cryptography/x509stores/my/
mkdir -p $myStore
cp *.pfx $myStore
echo "certificates installed"

# set the thumbprints in configuration files
file=../Test/appsettings.json
sed -i "s/\"EncryptionCertThumbprint\": \".*\"/\"EncryptionCertThumbprint\": \"$encthumb\"/g" $file
sed -i "s/\"SigningCertThumbprint\": \".*\"/\"SigningCertThumbprint\": \"$signthumb\"/g" $file
file=../Auth/appsettings.json
sed -i "s/\"EncryptionCertThumbprint\": \".*\"/\"EncryptionCertThumbprint\": \"$encthumb\"/g" $file
sed -i "s/\"SigningCertThumbprint\": \".*\"/\"SigningCertThumbprint\": \"$signthumb\"/g" $file
file=../Management/appsettings.json
sed -i "s/\"EncryptionCertThumbprint\": \".*\"/\"EncryptionCertThumbprint\": \"$encthumb\"/g" $file
echo "appsettings.json updated"
