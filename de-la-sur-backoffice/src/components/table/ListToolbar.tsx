import type { ReactNode } from "react";
import { Col, Form, InputGroup, Row } from "react-bootstrap";
import { LuSearch } from "react-icons/lu";
import { FormSelect } from "@/components/wrappers/Select";

type ListToolbarProps = {
  search: string;
  onSearchChange: (value: string) => void;
  searchPlaceholder?: string;
  total: number;
  pageSize: number;
  onPageSizeChange: (value: number) => void;
  filters?: ReactNode;
};

const ListToolbar = ({
  search,
  onSearchChange,
  searchPlaceholder = "Buscar...",
  total,
  pageSize,
  onPageSizeChange,
  filters,
}: ListToolbarProps) => (
  <div className="border-bottom p-3">
    <Row className="g-2 align-items-center">
      <Col lg={4} md={6}>
        <InputGroup>
          <InputGroup.Text aria-hidden="true"><LuSearch /></InputGroup.Text>
          <Form.Control
            type="search"
            aria-label={searchPlaceholder}
            placeholder={searchPlaceholder}
            value={search}
            onChange={(event) => onSearchChange(event.target.value)}
          />
        </InputGroup>
      </Col>
      {filters}
      <Col className="d-flex align-items-center justify-content-lg-end gap-2">
        <span className="text-muted text-nowrap">{total} {total === 1 ? "resultado" : "resultados"}</span>
        <FormSelect
          aria-label="Resultados por página"
          className="w-auto"
          value={pageSize}
          onChange={(event) => onPageSizeChange(Number(event.target.value))}
        >
          <option value={10}>10 por página</option>
          <option value={25}>25 por página</option>
          <option value={50}>50 por página</option>
        </FormSelect>
      </Col>
    </Row>
  </div>
);

export default ListToolbar;
