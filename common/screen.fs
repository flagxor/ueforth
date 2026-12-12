\ Copyright 2026 Bradley D. Nelson
\
\ Licensed under the Apache License, Version 2.0 (the "License");
\ you may not use this file except in compliance with the License.
\ You may obtain a copy of the License at
\
\     http://www.apache.org/licenses/LICENSE-2.0
\
\ Unless required by applicable law or agreed to in writing, software
\ distributed under the License is distributed on an "AS IS" BASIS,
\ WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
\ See the License for the specific language governing permissions and
\ limitations under the License.

: screen r|
also DEFINED? termios [IF] termios [THEN]
also internals also ansi also forth
current @
vocabulary screen  screen definitions

variable caret
: at-caret   caret @ 64 /mod at-xy ;
: +caret! ( n -- ) caret @ + 1024 mod caret ! at-caret ;

: refresh
   16 0 do 0
     i at-xy scr @ block i 64 * + 64 type
     64 i at-xy 124 ( pipe ) emit
   loop
   0 16 at-xy 64 0 do [char] - emit loop
   0 17 at-xy scr @ . ."       ^X=Exit ^W=Wipe ^L=Refresh"
   0 +caret!
;

: +scr! ( n -- ) scr @ + 0 max scr ! refresh flush ;
: input ( ch -- ) at-caret dup emit scr @ block caret @ + c! update 1 +caret! ;

: handle-esc
    key
    dup [char] [ = if drop
       key
       dup [char] A = if drop -64 +caret! exit then
       dup [char] B = if drop 64 +caret! exit then
       dup [char] C = if drop 1 +caret! exit then
       dup [char] D = if drop -1 +caret! exit then
       dup [char] 5 = if drop key drop -1 +scr! exit then
       dup [char] 6 = if drop key drop 1 +scr! exit then
       drop exit
    then
    drop
;

: handle-key ( ch -- )
   dup 27 = if drop handle-esc exit then
   dup [char] X [char] @ - = if drop rdrop exit then
   dup [char] W [char] @ - = if drop scr @ block 1024 bl fill update refresh exit then
   dup [char] H [char] @ - = over 127 = or if drop -1 +caret! bl input -1 +caret! exit then
   dup 10 = over 13 = or if drop 64 caret @ 64 mod - +caret! exit then
   dup bl >= if input exit then
   drop page refresh
;

: run   begin *key handle-key again ;
: edit ( n -- ) scr ! page refresh run flush 0 18 at-xy ;
: e   scr @ edit ;

previous previous previous previous current ! screen
| evaluate ;
