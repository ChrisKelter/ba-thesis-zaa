#!/bin/sh
keyname=jwk
openssl genrsa -out $keyname.pem 4096 &&
openssl rsa -in $keyname.pem -pubout -out $keyname.pub.pem &&

mkdir -p Auth/Keys/
cp $keyname.pem Auth/Keys/ &&
cp $keyname.pub.pem Auth/Keys/ &&

mkdir -p Test/bin/Debug/net5.0/Keys/
cp $keyname.pem Test/bin/Debug/net5.0/Keys/ &&
cp $keyname.pub.pem Test/bin/Debug/net5.0/Keys/ 

rm -f $keyname.pem $keyname.pub.pem

openssl req -x509 -newkey rsa:4096 -keyout key.pem -out cert.pem -days 1 -nodes
