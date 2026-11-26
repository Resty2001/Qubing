# Qubing 연구 자료

연구·테스트 파일을 게임의 `Assets` 밖으로 보관한다. Unity는 이 폴더의 C#과 Resources를 자동으로 임포트하지 않는다.
실제 게임 판정기 A1(`../Assets/Scripts/Core/SoftLockDetector.cs`)과 게임 코드는 기존 위치에 유지한다.

## 현재 구조

- `unity/Assets/Scripts/Research/`: A2, A3, 합성 입력 로더와 Runner
- `unity/Assets/Scripts/Tests/`: 기존 EditMode·PlayMode 테스트 및 asmdef
- `unity/Assets/QubingResearch/`: 원본 합성 입력 Resources
- `relocation-manifest.json`: 원래 경로별 SHA-256과 정리 시점 HEAD
- `scripts/prepare_unity_project.py`: 무결성 검사 및 별도 Unity 프로젝트 준비
- `local-sources.md`: 저장소 밖 연구 자료의 위치와 역할

`.meta` 및 파일 내용은 그대로 이동했다. 기존 미추적 연구 파일도 보존했으며, 이 정리는 새 실험이나 새로운 검증 성공을 의미하지 않는다.
`unity/` 보관 파일은 `.gitattributes`로 Git 줄바꿈 변환을 끄고 원본 바이트와 해시를 보존한다.
실험 기준 커밋은 `4f291e4422f8532760e8909468066a9e83fdec2a`이며 현재 정리 시점 HEAD는 manifest에 별도로 기록한다.

## 검증 및 Unity 재현

Python 3.9 이상으로 저장소 루트에서 실행한다. 첫 명령은 파일 해시만 검사한다.

```powershell
python Research/scripts/prepare_unity_project.py
python Research/scripts/prepare_unity_project.py --output C:/QubingReplay/Project
powershell -ExecutionPolicy Bypass -File Tools/run-unity-tests.ps1 -ProjectPath C:/QubingReplay/Project
```

출력 경로는 존재하지 않는 저장소 밖 폴더여야 한다. 도구는 현재 게임의 Assets/Packages/ProjectSettings 복사본에 보관 파일을 원래 경로로 복원한다.
Unity 6000.3.3f1 및 기존 패키지를 사용한다. 버전을 업그레이드하지 않는다.
현재 게임 코드가 실험 당시 코드와 달라진 경우 과거 실험의 완전한 재현을 뜻하지 않는다. 정확한 실험 재현에는 해당 실험의 소스 해시와 환경 기록을 함께 확인해야 한다.

기본 프로젝트에서는 연구 테스트가 검색되지 않는다. 기존 테스트 실행 도구는 별도 프로젝트를 지정하지 않은 상태의 테스트 누락과 0건 테스트를 성공으로 보고하지 않는다.
현재 게임 씬·프리팹·Inspector 설정은 이동 대상이 아니다. 알고리즘 성능은 테스트 XML의 실행 시간으로 판단하지 않는다.

## 공개 자료 정리 범위

이 폴더 정리는 Assets 분리와 원본 보관을 위한 단계다. 외부 경로의 전체 자료를 그대로 복사하거나 공개 권한을 부여하지 않는다.
빌드 실행 파일·캐시·백업 ZIP·개인 경로가 포함된 원본 로그는 그대로 커밋할 공개 자료에 포함하지 않는다.
공개용 문서·통계·로그 정제, 라이선스 확인 및 업로드는 별도 범위를 확인한 뒤 진행한다.
