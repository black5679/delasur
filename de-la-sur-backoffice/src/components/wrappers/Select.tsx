import ReactSelect, {
  mergeStyles,
  type GroupBase,
  type Props,
  type StylesConfig,
} from "react-select";
import { Children, isValidElement, type ChangeEvent, type ReactNode } from "react";

type SelectProps<Option, IsMulti extends boolean, Group extends GroupBase<Option>> = Props<Option, IsMulti, Group> & {
  isInvalid?: boolean;
  isValid?: boolean;
};

const Select = <Option, IsMulti extends boolean = false, Group extends GroupBase<Option> = GroupBase<Option>>({
  isInvalid = false,
  isValid = false,
  styles,
  ...props
}: SelectProps<Option, IsMulti, Group>) => {
  const validationStyles: StylesConfig<Option, IsMulti, Group> = {
    control: (base, state) => {
      const validationColor = isInvalid ? "#dc3545" : isValid ? "#198754" : base.borderColor;
      const focusShadow = isInvalid
        ? "0 0 0 .25rem rgba(220, 53, 69, .15)"
        : isValid
          ? "0 0 0 .25rem rgba(25, 135, 84, .15)"
          : base.boxShadow;

      return {
        ...base,
        borderColor: validationColor,
        boxShadow: state.isFocused ? focusShadow : base.boxShadow,
        "&:hover": { borderColor: validationColor },
      };
    },
  };

  return <ReactSelect {...props} styles={mergeStyles(styles ?? {}, validationStyles)} />;
};

export default Select;

type FormSelectOption = { value: string; label: ReactNode; isDisabled?: boolean };

type FormSelectProps = {
  value?: string | number;
  defaultValue?: string | number;
  onChange?: (event: ChangeEvent<HTMLSelectElement>) => void;
  children: ReactNode;
  className?: string;
  disabled?: boolean;
  required?: boolean;
  name?: string;
  id?: string;
  placeholder?: string;
  isInvalid?: boolean;
  "aria-label"?: string;
};

/** React-select adapter for existing Bootstrap-style single selects. */
export const FormSelect = ({
  value,
  defaultValue,
  onChange,
  children,
  disabled,
  required,
  name,
  id,
  placeholder,
  isInvalid,
  ...props
}: FormSelectProps) => {
  const options = Children.toArray(children).flatMap((child): FormSelectOption[] => {
    if (!isValidElement<{ value?: string | number; disabled?: boolean; children?: ReactNode }>(child)) return [];
    const fallbackValue = typeof child.props.children === "string" || typeof child.props.children === "number"
      ? child.props.children
      : "";
    return [{
      value: String(child.props.value ?? fallbackValue),
      label: child.props.children,
      isDisabled: child.props.disabled,
    }];
  });
  const currentValue = value ?? defaultValue;
  const selected = options.find(option => option.value === String(currentValue ?? "")) ?? null;

  return <Select<FormSelectOption>
      inputId={id}
      name={name}
      aria-label={props["aria-label"]}
      className={props.className}
      isDisabled={disabled}
      required={required}
      isInvalid={isInvalid}
      isSearchable={options.length > 7}
      options={options}
      value={selected}
      placeholder={placeholder ?? "Seleccionar"}
      onChange={option => onChange?.({ target: { value: option?.value ?? "" } } as ChangeEvent<HTMLSelectElement>)}
    />;
};
