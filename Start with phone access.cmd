@echo off
title DeWalt Finder (phones can look)
cd /d "%~dp0"
node server.mjs --wifi --open
pause
