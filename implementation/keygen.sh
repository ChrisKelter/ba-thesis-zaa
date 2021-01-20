#!/bin/bash
keyname=jwk
openssl genrsa -out $keyname.pem 4096 &&
openssl rsa -in $keyname.pem -pubout -out $keyname.pub.pem &&
mv $keyname.pem Auth/Keys/ &&
cp $keyname.pub.pem Auth/Keys/ &&
mv $keyname.pub.pem Management/Keys/