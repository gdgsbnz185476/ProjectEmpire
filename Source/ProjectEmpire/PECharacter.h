#pragma once

#include "CoreMinimal.h"
#include "GameFramework/Character.h"
#include "PECharacter.generated.h"

class USpringArmComponent;
class UCameraComponent;

UCLASS()
class PROJECTEMPIRE_API APECharacter : public ACharacter
{
	GENERATED_BODY()

public:
	APECharacter();

protected:
	virtual void BeginPlay() override;
	virtual void SetupPlayerInputComponent(class UInputComponent* PlayerInputComponent) override;

private:
	UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category = "Camera", meta = (AllowPrivateAccess = "true"))
	USpringArmComponent* CameraBoom;

	UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category = "Camera", meta = (AllowPrivateAccess = "true"))
	UCameraComponent* FollowCamera;
};