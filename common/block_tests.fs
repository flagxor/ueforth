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

e: test-1load
  use common/block_tests_blocks.fb
  1 load
  out: Alternate start in Block 1
  out: In Block 2
  out: In Block 3
  out: Back in Block 2
  out: In Block 3
  out: Back again in Block 2
  out: Back in Block 1
  out: In Block 3
  out: Back again in Block 1
;e

e: test-0load
  ( Allow 0 load is aberrant from the standard, maybe bad? )
  use common/block_tests_blocks.fb
  0 load
  out: Starting in Block 0
  out: In Block 2
  out: In Block 3
  out: Back in Block 2
  out: In Block 3
  out: Back again in Block 2
  out: Back in Block 0
  out: In Block 3
  out: Again back in Block 0
;e

e: test-list
  use common/block_tests_blocks.fb
  0 list
  1 list
  2 list
  3 list
  out: -------------------------------------------------- BLOCK 0 
  out: ." Starting in Block 0" cr                                     | 0 
  out: 2 load                                                         | 1 
  out: ." Back in Block 0" cr                                         | 2 
  out: 3 load                                                         | 3 
  out: ." Again back in Block 0" cr                                   | 4 
  out:                                                                | 5 
  out:                                                                | 6 
  out:                                                                | 7 
  out:                                                                | 8 
  out:                                                                | 9 
  out:                                                                | 10 
  out:                                                                | 11 
  out:                                                                | 12 
  out:                                                                | 13 
  out:                                                                | 14 
  out:                                                                | 15 
  out: -------------------------------------------------- BLOCK 1 
  out: ." Alternate start in Block 1" cr                              | 0 
  out: 2 load                                                         | 1 
  out: ." Back in Block 1" cr                                         | 2 
  out: 3 load                                                         | 3 
  out: ." Back again in Block 1" cr                                   | 4 
  out:                                                                | 5 
  out:                                                                | 6 
  out:                                                                | 7 
  out:                                                                | 8 
  out:                                                                | 9 
  out:                                                                | 10 
  out:                                                                | 11 
  out:                                                                | 12 
  out:                                                                | 13 
  out:                                                                | 14 
  out:                                                                | 15 
  out: -------------------------------------------------- BLOCK 2 
  out: ." In Block 2" cr                                              | 0 
  out: 3 load                                                         | 1 
  out: ." Back in Block 2" cr                                         | 2 
  out: 3 load                                                         | 3 
  out: ." Back again in Block 2" cr                                   | 4 
  out:                                                                | 5 
  out:                                                                | 6 
  out:                                                                | 7 
  out:                                                                | 8 
  out:                                                                | 9 
  out:                                                                | 10 
  out:                                                                | 11 
  out:                                                                | 12 
  out:                                                                | 13 
  out:                                                                | 14 
  out:                                                                | 15 
  out: -------------------------------------------------- BLOCK 3 
  out: ." In Block 3" cr                                              | 0 
  out:                                                                | 1 
  out:                                                                | 2 
  out:                                                                | 3 
  out:                                                                | 4 
  out:                                                                | 5 
  out:                                                                | 6 
  out:                                                                | 7 
  out:                                                                | 8 
  out:                                                                | 9 
  out:                                                                | 10 
  out:                                                                | 11 
  out:                                                                | 12 
  out:                                                                | 13 
  out:                                                                | 14 
  out:                                                                | 15 
;e
