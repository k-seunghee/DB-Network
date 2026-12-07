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
  CSharp_Samples/              C#으로 MongoDB 연동 (접속, 컬렉션 생성/삭제, 문서 추가·조회·수정·삭제, 암호화) — 수업 중 강사님 코드를 따라 작성
  SignUp_Unity/                Unity + MongoDB 회원가입·로그인·비밀번호 변경·게임 데이터 저장/로드
  MongoDB_0415_Unity/          Unity + MongoDB 연동 실습
Network/
  Thread/                      스레드, lock 동기화, EventWaitHandle 실습
  Server/                      TCP 서버 기초
  ServerClient/                TCP 서버·클라이언트(스레드, 패킷 직렬화), UDP 서버·클라이언트
  ClassExamples/               수업 번호 예제(Server00~10, Client00~10, Thread01~11, Other01~04) — 수업 중 강사님 코드를 따라 작성
```

## 실습 내용

### MySQL
- 기본 CRUD(insert, select, update, delete), 정렬(order by), 중복 제거(distinct), 그룹(group by), 검색(like), limit
- 테이블 생성과 제약조건(PRIMARY KEY, NOT NULL, DEFAULT, AUTO_INCREMENT)
- 사용자(user), 아이템(item), 인벤토리(inventory) 테이블 설계와 JOIN(별칭 포함)
- Unity에서 `MySql.Data` 라이브러리로 접속해 로그인·아이디 중복 확인·회원가입 함수 구현 (`MySQL_0401_UnityConnect/Scripts/DBManager.cs`)
  - UI 연결은 고정 값으로 호출하는 테스트 수준입니다.

### MongoDB
- `CSharp_Samples`: MongoDB C# 드라이버로 접속, 컬렉션 생성/삭제, 문서 추가·조회·수정·삭제, 동기/비동기 호출, 비밀번호 해시와 AES-256(PBKDF2) 암호화 예제를 따라 작성

#### `SignUp_Unity`
- `UserDB`(DB 접근) / `UserDTO`(데이터 전달 객체) / UI 매니저로 역할 분리
- 회원가입: 정규식 입력 검증(아이디 8~12자 영문·숫자, 첫 글자 숫자 불가 / 비밀번호 길이·허용 문자), 비밀번호 재입력 확인, 아이디 중복 확인
- 비밀번호는 SHA-1 해시로 저장, 로그인 시 동일한 방식으로 해시해 비교
- 로그인, 비밀번호 변경, 게임 데이터(체력, 탄약 등) 저장·불러오기

### Network
- TCP 서버: 클라이언트별 스레드 처리, `이름 길이 + 이름 + 체력` 패킷을 바이트 배열로 직렬화/파싱
- UDP 서버·클라이언트 (연결 없는 통신과 TCP의 차이)
- 멀티스레드: lock으로 공유 데이터 보호, 이벤트 핸들로 스레드 간 신호 전달

### ClassExamples (수업 중 강사님 코드를 따라 작성)
- `Server` / `Client`: IP 주소 다루기, TCP 서버(Listener, 접속 수락), 데이터 수신과 재전송, 소켓 직접 사용, 패킷 클래스 직렬화
- `Thread`: 스레드 생성과 실행, 비동기 호출과 콜백
- `Other`: 리플렉션(클래스·메서드 정보 조회), 엔디안과 바이트 배열 변환

## 한계와 개선점 (학습용 코드의 알려진 문제)

- 비밀번호에 솔트 없는 SHA-1을 사용 → 실무에서는 bcrypt/Argon2/PBKDF2 같은 방식 사용
- SQL/쿼리를 문자열로 이어 붙여서 인젝션 위험 → 파라미터화된 쿼리(`MySqlCommand.Parameters`), 필터 빌더 사용
- 아이디 중복 확인과 저장이 별도 단계 → 유니크 인덱스 필요
- 게임 클라이언트가 DB에 직접 접속하는 구조 → 서버(API)를 거치도록 변경 필요
- TCP 수신 코드는 한 번의 read로 패킷이 모두 온다고 가정 → 길이 기반 반복 수신 필요
- 학습용 코드라 DB 접속 정보(로컬 테스트 계정)가 코드에 들어 있습니다. 실서비스에서는 설정 파일/환경 변수로 분리해야 합니다.

## 사용 방법

Unity 스크립트는 각 폴더의 `Scripts/`를 Unity 프로젝트의 `Assets/` 아래에 복사해 사용합니다.
`MySql.Data.dll`, MongoDB 드라이버 DLL은 용량·라이선스 문제로 포함하지 않았으니 직접 추가해야 합니다.
