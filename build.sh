#!/bin/bash

docker build -t xo_image .
docker run -d -p 6543:6543 --name xo_container xo_image
