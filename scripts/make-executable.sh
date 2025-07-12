#!/bin/bash

# Make all scripts executable
chmod +x scripts/*.sh
chmod +x packaging/*.sh
chmod +x packaging/debian/postinst
chmod +x packaging/debian/prerm

echo "All scripts are now executable!"