# DB · Network Study

국비교육(SBS게임아카데미 대전, C#/Unity 과정)에서 공부한 **데이터베이스 연동**과 **네트워크 프로그래밍** 실습 모음입니다.
수업 중 강사님이 작성하신 코드를 따라 작성하며 익힌 실습과, 직접 정리한 학습 노트를 함께 올렸습니다. (학습 기록용이며, 직접 설계한 서비스가 아닙니다.)

## 구성
```
MySQL/
  MySQL_Study_Notes.txt        MySQL 학습 노트 (CRUD, 정렬·그룹·검색, 제약조건, 테이블 설계, JOIN)
  MySQL_Key_Points.txt         핵심 정리
  MySQL_0401_UnityConnect/     Unity(C#)와 MySQL 연동 스크립트
MongoDB/
  MongoDB_Study_Notes.txt      MongoDB 학습 노트 (컬렉션, 도큐먼트, 조회·수정, 연산자)
  SignUp_Unity/                Unity + MongoDB 회원가입·로그인·비밀번호 변경·게임 데이터 저장/로드
  MongoDB_0415_Unity/          Unity + MongoDB 연동 실습
Network/
  Thread/                      스레드, lock 동기화, EventWaitHandle 실습
  Server/                      TCP 서버 기초
  ServerClient/                TCP 서버·클라이언트(스레드, 패킷 직렬화), UDP 서버·클라이언트
```

## 실습 내용
### MySQL
- 기본 CRUD(insert, select, update, delete), 정렬(order by), 중복 제거(distinct), 그룹(group by), 검색(like), limit
- 테이블 생성과 제약조건(PRIMARY KEY, NOT NULL, DEFAULT, AUTO_INCREMENT)
- 사용자(user), 아이템(item), 인벤토리(inventory) 테이블 설계와 JOIN(별칭 포함)
- Unity에서 `MySql.Data` 라이브러리로 접속해 로그인·아이디 중복 확인·회원가입 함수 구현 (`MySQL_0401_UnityConnect/Scripts/DBManager.cs`)
  - UI 연결은 고정 값으로 호출하는 테스트 수준입니다.

#### `SignUp_Unity`
- `UserDB`(DB 접근) / `UserDTO`(데이터 전달 객체) / UI 매니저로 역할 분리
- 회원가입: 정규식 입력 검증(아이디 8~12자 영문·숫자, 첫 글자 숫자 불가 / 비밀번호 길이·허용 문자), 비밀번호 재입력 확인, 아이디 중복 확인
- 비밀번호는 SHA-1 해시로 저장, 로그인 시 동일한 방식으로 해시해 비교
- 로그인, 비밀번호 변경, 게임 데이터(체력, 탄약 등) 저장·불러오기

### Network
- TCP 서버: 클라이언트별 스레드 처리, `이름 길이 + 이름 + 체력` 패킷을 바이트 배열로 직렬화/파싱
- UDP 서버·클라이언트 (연결 없는 통신과 TCP의 차이)
- 멀티스레드: lock으로 공유 데이터 보호, 이벤트 핸들로 스레드 간 신호 전달
